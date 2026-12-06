using System.Collections.Immutable;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.NumberOfWaysToArriveAtDestination;

// The shortest-path relation, frozen when the graph is built: a step is a road that stays on a
// shortest path (Dist here minus the road's time equals the far end's Dist), and every node's
// accepted successors are laid out once, indexed by the node's own id. Reading a stored view
// instead of filtering the mutable Dist per call makes the IDagSuccessors promise a fact of the
// built graph rather than of a field a consumer can change afterwards.
internal readonly struct WaysSuccessors(ImmutableArray<ListChildren<WaysNode>> children)
    : IDagSuccessors<WaysNode, ListChildren<WaysNode>>
{
    public ListChildren<WaysNode> Successors(WaysNode node) => children[node.Id];

    internal static WaysSuccessors Build(WaysNode[] nodes)
    {
        var built = ImmutableArray.CreateBuilder<ListChildren<WaysNode>>(nodes.Length);

        foreach (var node in nodes)
        {
            var children = new List<WaysNode>();

            foreach (var (time, target) in node.Edges)
            {
                if (node.Dist - time == target.Dist)
                {
                    children.Add(target);
                }
            }

            built.Add(new ListChildren<WaysNode>(children));
        }

        return new WaysSuccessors(built.MoveToImmutable());
    }
}
