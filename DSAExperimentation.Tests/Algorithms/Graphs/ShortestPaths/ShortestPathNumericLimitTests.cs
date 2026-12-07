using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// The shortest-path loops' numeric limit, pinned as SemiringLawTests pins min-plus's: path sums must
// fit the weight type. Dijkstra adds unchecked, so an integer path sum past int.MaxValue wraps negative
// and is reported as a distance below every real one; within the type the answer is exact. Not a law -
// the stated limit, until a checked or saturating realization is chosen (the ledger's G6).
public sealed class ShortestPathNumericLimitTests
{
    [Fact]
    public void Dijkstra_IntegerPathSumPastTheType_WrapsNegative()
    {
        var graph = new IntGraph([[(int.MaxValue, 1)], [(1, 2)], []]);

        var distances = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, 0);

        Assert.Equal(int.MaxValue, distances[1]);
        Assert.Equal(int.MinValue, distances[2]);
    }

    [Fact]
    public void Dijkstra_IntegerPathSumWithinTheType_IsExact()
    {
        var graph = new IntGraph([[(int.MaxValue - 1, 1)], [(1, 2)], []]);

        var distances = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, 0);

        Assert.Equal(int.MaxValue, distances[2]);
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
