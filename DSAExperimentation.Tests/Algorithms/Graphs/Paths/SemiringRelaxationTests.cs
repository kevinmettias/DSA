using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// Bellman-Ford's algebra (round 9, I4), against independent answers on random directed graphs: under
// min-plus with negative edges it is BellmanFord - the same verdict on a negative cycle, the same
// distances when there is none - and under max-min, where no cycle improves a path, it always converges
// to the widest values SemiringPathSearch finds. A vertex the source cannot reach stays unset.
public sealed class SemiringRelaxationTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 60;
    private const int EdgeCount = 60;
    private const int MinWeight = -2;
    private const int MaxWeight = 9;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void FromSource_OverMinPlus_IsBellmanFord()
    {
        var random = new Random(Seed);
        var verdicts = new HashSet<bool>();

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (weighted, source) = (new IntGraph(RandomGraph(random, MinWeight)), random.Next(VertexCount));

            var outcome = SemiringRelaxation.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(
                weighted, Universe, source, out var best);
            var reference = BellmanFord.TryComputeDistances<IntGraph, ArrayVertices<int>, int, IntEdges, int>(
                weighted, Universe, source, out var distances);

            Assert.Equal(reference ? RelaxationOutcome.Settled : RelaxationOutcome.CycleImproves, outcome);
            verdicts.Add(reference);

            if (!reference)
            {
                continue;
            }

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(distances.TryGetValue(vertex, out var expected), best.TryGetValue(vertex, out var actual));
                Assert.Equal(expected, actual);
            }
        }

        Assert.Equal(2, verdicts.Count);
    }

    [Fact]
    public void FromSource_OverMaxMin_ConvergesToTheWidestPaths()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (weighted, source) = (new IntGraph(RandomGraph(random, 1)), random.Next(VertexCount));

            Assert.Equal(RelaxationOutcome.Settled, SemiringRelaxation.FromSource<MaxMin<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(
                weighted, Universe, source, out var best));
            var widest = SemiringPathSearch.FromSource<MaxMin<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(widest.TryGetValue(vertex, out var expected), best.TryGetValue(vertex, out var actual));
                Assert.Equal(expected, actual);
            }
        }
    }

    // The path 29 -> 28 -> ... -> 0 read from vertex 0 up: a round improves one value, so all 29 rounds improve one and
    // only the round after them can show that nothing is left to improve.
    [Fact]
    public void FromSource_APathThatTakesEveryRound_IsSettled()
    {
        List<(int Weight, int Target)>[] adjacency = [[], .. Enumerable.Range(0, VertexCount - 1).Select(next => new List<(int, int)> { (-1, next) })];

        var outcome = SemiringRelaxation.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(
            new IntGraph(adjacency), Universe, VertexCount - 1, out var best);

        Assert.Equal(RelaxationOutcome.Settled, outcome);
        Assert.True(best.TryGetValue(0, out var farthest));
        Assert.Equal(1 - VertexCount, farthest);
    }

    private static List<(int Weight, int Target)>[] RandomGraph(Random random, int minWeight)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(minWeight, MaxWeight + 1), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
