using DSAExperimentation.LeetCode.Solutions.NumberOfWaysToArriveAtDestination;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.Tests.NumberOfWaysToArriveAtDestination;

// The stored relation the fold walks: it is the DAG W1's suite requires, and every edge it holds
// strictly decreases the distance to the destination, which is the acyclicity the IDagSuccessors
// promise rests on. The law is composed rather than inherited because this public test class
// cannot name the internal solution types in a base list.
public sealed partial class WaysSuccessorsTests
{
    private readonly WaysGraph _graph = Sample();

    [Fact]
    public void DagLaw_APathNeverReEntersAVertexItHolds() =>
        Assert.Empty(SuccessorLaws.DagViolations<
            WaysNode, WaysSuccessors, ListChildren<WaysNode>>(_graph.Successors, [_graph.Start]));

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

    // LC 1976's own example: intersection 0 to 6, with more than one shortest journey to the end.
    private static WaysGraph Sample() => WaysGraph.Build(
        7,
        [
            [0, 6, 7], [0, 1, 2], [1, 2, 3], [1, 3, 3], [6, 3, 3], [6, 5, 1], [3, 5, 1], [3, 4, 5], [5, 4, 2],
        ]);

    // The graph exposes its start; the roads are bi-directional, so they reach every intersection.
    private static List<WaysNode> AllNodes(WaysGraph graph)
    {
        var nodes = new List<WaysNode>();
        var seen = new HashSet<WaysNode>();
        var pending = new Stack<WaysNode>([graph.Start]);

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
