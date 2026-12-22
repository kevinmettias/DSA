using DSAExperimentation.Algorithms.Graphs.MinimumSpanningTrees;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// W9: Prim, Boruvka and Kruskal MST strategies agree on forest weight; Johnson matches repeated
// Dijkstra, Yen enumerates paths in nondecreasing order, bidirectional Dijkstra agrees on distance,
// and contraction hierarchies preserve distances while adding shortcuts.
public sealed class W9StrategyTests
{
    [Fact]
    public void MstStrategies_AgreeOnForestWeight()
    {
        (int A, int B, int Weight)[] edges =
        [
            (0, 1, 1), (1, 2, 2), (0, 2, 5), (2, 3, 1), (1, 3, 4),
        ];
        var kruskal = MstStrategies.Kruskal(4, edges);

        Assert.Equal(kruskal, MstStrategies.Prim(4, edges));
        Assert.Equal(kruskal, MstStrategies.Boruvka(4, edges));
    }

    [Fact]
    public void ShortestPathStrategies_MatchKnownGraph()
    {
        (int From, int To, int Weight)[] edges =
        [
            (0, 1, 4), (0, 2, 1), (2, 1, 2), (1, 3, 1), (2, 3, 6), (3, 4, 2),
        ];
        var johnson = ShortestPathStrategies.Johnson(5, edges);

        for (var source = 0; source < 5; source++)
        {
            var dijkstra = ShortestPathStrategies.Dijkstra(5, edges, source);

            for (var target = 0; target < 5; target++)
            {
                Assert.Equal(dijkstra[target], johnson[source][target]);
            }
        }

        Assert.Equal(6, ShortestPathStrategies.BidirectionalDijkstra(5, edges, 0, 4));

        var paths = ShortestPathStrategies.Yen(5, edges, 0, 4, 3);
        Assert.NotEmpty(paths);
        for (var index = 1; index < paths.Count; index++)
        {
            Assert.True(paths[index - 1].Cost <= paths[index].Cost);
        }

        var hierarchy = new ShortestPathStrategies.ContractionHierarchy(5, edges);
        Assert.Equal(6, hierarchy.Distance(0, 4));
        Assert.Equal(ShortestPathStrategies.Dijkstra(5, edges, 0)[4], hierarchy.Distance(0, 4));
        Assert.True(hierarchy.ShortcutCount > 0);
    }
}
