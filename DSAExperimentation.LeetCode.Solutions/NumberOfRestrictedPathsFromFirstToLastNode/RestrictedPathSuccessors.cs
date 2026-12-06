using System.Collections.Immutable;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.NumberOfRestrictedPathsFromFirstToLastNode;

// The restricted relation, frozen when the graph is built: a step is a neighbor with a strictly
// smaller distance to the last node, and every node's accepted successors are laid out once,
// indexed by the node's own id. Reading a stored view instead of filtering the mutable Dist per
// call is what makes the IDagSuccessors promise a fact of the built graph rather than of a field
// a consumer can change afterwards.
internal readonly struct RestrictedPathSuccessors(ImmutableArray<ListChildren<RestrictedPathNode>> children)
    : IDagSuccessors<RestrictedPathNode, ListChildren<RestrictedPathNode>>
{
    public ListChildren<RestrictedPathNode> Successors(RestrictedPathNode node) => children[node.Id - 1];

    internal static RestrictedPathSuccessors Build(RestrictedPathNode[] nodes)
    {
        var built = ImmutableArray.CreateBuilder<ListChildren<RestrictedPathNode>>(nodes.Length);

        foreach (var node in nodes)
        {
            var children = new List<RestrictedPathNode>();

            foreach (var (_, target) in node.Edges)
            {
                if (target.Dist < node.Dist)
                {
                    children.Add(target);
                }
            }

            built.Add(new ListChildren<RestrictedPathNode>(children));
        }

        return new RestrictedPathSuccessors(built.MoveToImmutable());
    }
}
