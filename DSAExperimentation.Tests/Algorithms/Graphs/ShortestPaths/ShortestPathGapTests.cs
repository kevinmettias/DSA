using DSAExperimentation.Algorithms.Graphs.Closure;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// IDA*, weighted bidirectional Dijkstra/A*, and transitive reduction strategy witnesses.
public sealed class ShortestPathGapTests
{
    private static readonly (int From, int To, int Weight)[] Graph =
    [
        (0, 1, 4), (0, 2, 1), (1, 3, 1), (2, 1, 2), (3, 4, 3), (2, 3, 5),
    ];

    [Fact]
    public void WeightedBidirectionalAndIdaStar_MatchDijkstra()
    {
        var expected = ShortestPathStrategies.Dijkstra(5, Graph, 0);
        Assert.Equal(7, expected[4]);
        Assert.Equal(7, ShortestPathStrategies.BidirectionalDijkstra(5, Graph, 0, 4));
        Assert.Equal(7, BidirectionalWeightedSearch.AStar(5, Graph, 0, 4, vertex => vertex == 4 ? 0 : 1));
        Assert.Equal(7, IdaStar.ShortestDistance(5, Graph, 0, 4, _ => 0));
        Assert.Equal(int.MaxValue, IdaStar.ShortestDistance(5, [(0, 1, 1)], 0, 4, _ => 0));
    }

    [Fact]
    public void TransitiveReduction_PreservesReachability()
    {
        (int From, int To)[] edges = [(0, 1), (1, 2), (0, 2)];
        var reduction = TransitiveClosure.Reduction(3, edges);

        Assert.Equal(2, reduction.Count);
        Assert.DoesNotContain((0, 2), reduction);
        var before = TransitiveClosure.Closure(3, edges);
        var after = TransitiveClosure.Closure(3, reduction);
        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                Assert.Equal(before[row, column], after[row, column]);
            }
        }
    }
}
