using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// SemiringRelaxation's workspace form (the review of cc92615f, finding 6): one stamped map, allocated once,
// serves a relaxation from every vertex, cleared in O(1) between runs, and every run's values and verdict
// equal the allocating overload's; once warm, a hundred runs allocate nothing, since rounds of relaxation
// keep no state but the caller's map.
public sealed class SemiringRelaxationWorkspaceTests
{
    private const int VertexCount = 24;
    private const int EdgeCount = 70;
    private const int Seed = 2026;
    private const int Runs = 100;
    private const int AllocationAllowanceBytes = 1024;
    private const int MeasuredBatches = 3;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void OneStampedMap_ServesARelaxationFromEveryVertex()
    {
        var graph = new IntGraph(RandomGraph(new Random(Seed)));
        var best = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);

        for (var source = 0; source < VertexCount; source++)
        {
            best.Clear();

            var outcome = SemiringRelaxation.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>>(graph, Universe, source, best);
            var expectedOutcome = SemiringRelaxation.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(
                graph, Universe, source, out var expected);

            Assert.Equal(expectedOutcome, outcome);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(expected.TryGetValue(vertex, out var want), best.TryGetValue(vertex, out var got));
                Assert.Equal(want, got);
            }
        }
    }

    [Fact]
    public void OverAStampedMap_RepeatedRunsAllocateNothing()
    {
        var graph = new IntGraph(RandomGraph(new Random(Seed)));
        var best = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);
        Run(graph, best, 0);

        // The least of three warmed batches: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // batch. Batching absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT recompilation.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();

            for (var run = 0; run < Runs; run++)
            {
                best.Clear();
                Run(graph, best, run % VertexCount);
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        Assert.True(least < AllocationAllowanceBytes);
    }

    private static RelaxationOutcome Run(IntGraph graph, StampedDenseVertexMap<int, int, ArrayVertices<int>> best, int source) =>
        SemiringRelaxation.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int,
            StampedDenseVertexMap<int, int, ArrayVertices<int>>>(graph, Universe, source, best);

    // Non-negative weights with some zeros and repeats, so paths tie and improve over several rounds.
    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(10), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
