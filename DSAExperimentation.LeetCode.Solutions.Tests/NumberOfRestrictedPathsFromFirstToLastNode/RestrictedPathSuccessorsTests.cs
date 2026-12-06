using DSAExperimentation.LeetCode.Solutions.NumberOfRestrictedPathsFromFirstToLastNode;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.Tests.NumberOfRestrictedPathsFromFirstToLastNode;

// The stored relation the fold walks: it is the DAG W1's suite requires, and every edge it holds
// strictly decreases the distance to the last node, which is the acyclicity the IDagSuccessors
// promise rests on. The law is composed rather than inherited because this public test class
// cannot name the internal solution types in a base list.
public sealed partial class RestrictedPathSuccessorsTests
{
    private readonly RestrictedPathGraph _graph = Sample();

    [Fact]
    public void DagLaw_APathNeverReEntersAVertexItHolds() =>
        Assert.Empty(SuccessorLaws.DagViolations<
            RestrictedPathNode, RestrictedPathSuccessors, ListChildren<RestrictedPathNode>>(
            _graph.Successors, [_graph.First]));

    [Fact]
    public void Successors_EveryStoredEdge_StrictlyDecreasesDist()
    {
        foreach (var node in AllNodes(_graph))
        {
            var children = _graph.Successors.Successors(node);

            for (var i = 0; i < children.Count; i++)
            {
                Assert.True(children.Get(i).Dist < node.Dist);
            }
        }
    }

    [Fact]
    public void Successors_OrderingByDecreasingDist_IsATopologicalOrder()
    {
        var nodes = AllNodes(_graph).OrderByDescending(node => node.Dist).ToList();
        var rank = nodes.Select((node, index) => (node, index)).ToDictionary(pair => pair.node, pair => pair.index);

        foreach (var node in nodes)
        {
            var children = _graph.Successors.Successors(node);

            for (var i = 0; i < children.Count; i++)
            {
                Assert.True(rank[node] < rank[children.Get(i)]);
            }
        }
    }

    // LC 1786's own example: node 1 to node 5, every edge making a different restricted family.
    private static RestrictedPathGraph Sample() => RestrictedPathGraph.Build(
        5,
        [[1, 2, 3], [1, 3, 3], [2, 3, 1], [1, 4, 2], [3, 4, 4], [3, 5, 2], [4, 5, 2]]);

    // The graph exposes its first node; the undirected edges reach every other one.
    private static List<RestrictedPathNode> AllNodes(RestrictedPathGraph graph)
    {
        var nodes = new List<RestrictedPathNode>();
        var seen = new HashSet<RestrictedPathNode>();
        var pending = new Stack<RestrictedPathNode>([graph.First]);

        while (pending.Count > 0)
        {
            var node = pending.Pop();

            if (!seen.Add(node))
            {
                continue;
            }

            nodes.Add(node);

            foreach (var (_, target) in node.Edges)
            {
                pending.Push(target);
            }
        }

        return nodes;
    }
}
