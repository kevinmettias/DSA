using DSAExperimentation.Algorithms.Graphs.Compilers;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Compilers;

// Against what the words mean: a node dominates another when the entry no longer reaches that one once the node is taken out.
public sealed class DominatorsTests
{
    [Fact]
    public void Compute_OnRandomGraphs_FindsTheNodesNoWayAvoids()
    {
        foreach (var (nodeCount, edges) in RandomGraphs())
        {
            var dominators = Dominators.Compute(nodeCount, edges);
            var reached = ReachedWithout(-1, nodeCount, edges);

            for (var node = 0; node < nodeCount; node++)
            {
                var expected = Enumerable.Range(0, nodeCount)
                    .Where(other => reached.Contains(node) && !ReachedWithout(other, nodeCount, edges).Contains(node));

                Assert.Equal(expected, dominators[node].Order());
            }
        }
    }

    [Fact]
    public void ImmediateDominators_OnRandomGraphs_AgreeWithLengauerAndTarjan()
    {
        foreach (var (nodeCount, edges) in RandomGraphs())
        {
            Assert.Equal(Dominators.ImmediateDominators(nodeCount, edges), LengauerTarjan.ImmediateDominators(nodeCount, edges));
        }
    }

    // The frontier of a node holds the nodes it does not dominate, or is itself, one of whose predecessors it does dominate.
    [Fact]
    public void DominanceFrontiers_OnRandomGraphs_HoldTheFirstNodesNotDominated()
    {
        foreach (var (nodeCount, edges) in RandomGraphs())
        {
            var dominators = Dominators.Compute(nodeCount, edges);
            var frontiers = Dominators.DominanceFrontiers(nodeCount, edges);

            for (var node = 0; node < nodeCount; node++)
            {
                var expected = edges
                    .Where(edge => dominators[edge.From].Contains(node) && (edge.To == node || !dominators[edge.To].Contains(node)))
                    .Select(edge => edge.To)
                    .Distinct();

                Assert.Equal(expected.Order(), frontiers[node].Order());
            }
        }
    }

    // A chain, and an edge from its end back to its second node, for which the whole chain is searched and then shortened.
    [Fact]
    public void ImmediateDominators_OfAChainAsLongAsTheGraph_AreTheNodesBefore()
    {
        const int Nodes = 50_000;
        (int, int)[] edges = [.. Enumerable.Range(1, Nodes - 1).Select(node => (node - 1, node)), (Nodes - 1, 1)];

        Assert.Equal(Enumerable.Range(-1, Nodes), LengauerTarjan.ImmediateDominators(Nodes, edges));
    }

    [Fact]
    public void Compute_ForMoreNodesThanAWordHasBits_KeepsThemApart()
    {
        const int Nodes = 100;
        (int, int)[] chain = [.. Enumerable.Range(1, Nodes - 1).Select(node => (node - 1, node))];

        Assert.Equal(Enumerable.Range(0, Nodes), Dominators.Compute(Nodes, chain)[^1].Order());
        Assert.Equal(Enumerable.Range(-1, Nodes), Dominators.ImmediateDominators(Nodes, chain));
    }

    private static IEnumerable<(int NodeCount, (int From, int To)[] Edges)> RandomGraphs()
    {
        var random = new Random(20261224);

        for (var graph = 0; graph < 400; graph++)
        {
            var nodeCount = random.Next(1, 10);
            yield return (nodeCount, [.. Enumerable.Range(0, random.Next(2 * nodeCount)).Select(_ => (random.Next(nodeCount), random.Next(nodeCount)))]);
        }
    }

    private static HashSet<int> ReachedWithout(int missing, int nodeCount, (int From, int To)[] edges)
    {
        var reached = missing == 0 ? new HashSet<int>() : [0];

        for (var round = 0; round < nodeCount; round++)
        {
            reached.UnionWith(edges.Where(edge => reached.Contains(edge.From) && edge.To != missing).Select(edge => edge.To).ToArray());
        }

        return reached;
    }
}
