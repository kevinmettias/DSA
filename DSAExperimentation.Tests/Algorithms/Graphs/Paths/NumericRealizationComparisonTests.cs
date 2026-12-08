using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// The review of cc92615f, finding 7: the numeric shortest paths against the algebraic realizations on the
// same problems. Within the type every form agrees - Dijkstra with the semiring search under the saturating
// and the checked min-plus, Bellman-Ford with the semiring relaxation under both. At the type's edge they
// part, each as its contract says: on a two-edge path whose length passes int.MaxValue the numeric forms
// wrap to a large negative distance, the saturating realization reads the far vertex as unreached, and the
// checked one refuses the path.
public sealed class NumericRealizationComparisonTests
{
    private const int VertexCount = 30;
    private const int EdgeCount = 90;
    private const int MaxWeight = 20;
    private const int Graphs = 20;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);
    private static readonly ArrayVertices<int> Chain = new([0, 1, 2]);

    [Fact]
    public void WithinTheType_EveryFormAgrees()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var weighted = new IntGraph(RandomGraph(random));
            var source = random.Next(VertexCount);

            var dijkstra = ShortestPath.DijkstraByDecreaseKey<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source);
            var saturating = SemiringPathSearch.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source);
            var checkedSearch = SemiringPathSearch.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source);
            Assert.True(BellmanFord.TryComputeDistances<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source, out var bellmanFord));
            Assert.True(SemiringRelaxation.TryFromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source, out var relaxed));

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                var reached = dijkstra.TryGetValue(vertex, out var expected);

                Assert.Equal(reached, saturating.TryGetValue(vertex, out var bySaturating));
                Assert.Equal(reached, checkedSearch.TryGetValue(vertex, out var byChecked));
                Assert.Equal(reached, bellmanFord.TryGetValue(vertex, out var byBellmanFord));
                Assert.Equal(reached, relaxed.TryGetValue(vertex, out var byRelaxation));

                if (reached)
                {
                    Assert.Equal(expected, bySaturating);
                    Assert.Equal(expected, byChecked);
                    Assert.Equal(expected, byBellmanFord);
                    Assert.Equal(expected, byRelaxation);
                }
            }
        }
    }

    [Fact]
    public void PastTheType_TheNumericFormsWrap_TheSaturatingUnreach_TheCheckedRefuse()
    {
        var weighted = new IntGraph([[(int.MaxValue - 1, 1)], [(10, 2)], []]);

        var dijkstra = ShortestPath.DijkstraByDecreaseKey<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Chain, 0);
        BellmanFord.TryComputeDistances<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Chain, 0, out var bellmanFord);
        var saturating = SemiringPathSearch.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Chain, 0);
        SemiringRelaxation.TryFromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Chain, 0, out var relaxed);

        Assert.True(dijkstra.TryGetValue(2, out var wrapped) && wrapped < 0);
        Assert.True(bellmanFord.TryGetValue(2, out var wrappedAgain) && wrappedAgain < 0);
        Assert.False(saturating.TryGetValue(2, out _));
        Assert.False(relaxed.TryGetValue(2, out _));
        Assert.Throws<OverflowException>(() => SemiringPathSearch.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Chain, 0));
        Assert.Throws<OverflowException>(() => SemiringRelaxation.TryFromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Chain, 0, out _));
    }

    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(MaxWeight + 1), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
