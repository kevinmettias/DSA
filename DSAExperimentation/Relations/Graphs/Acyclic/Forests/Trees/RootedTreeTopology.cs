namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// ITreeTopology, not merely IDagTopology, so a fold needs no revisit-tracking. A tree
// ParentArrayTree.Build made is valid when built: a parent array gives every node exactly
// one parent, and Build checks that every node reaches the root. Children is a public
// list, though, so the validation lasts only until the first mutation; after it, and for a
// tree a caller wires by hand, the claim is the caller's precondition - the question D15
// asks of BinaryTreeNode (ARCHITECTURE.md §21.7, realizations of a structural invariant).
/// <summary>
/// The tree topology witness for <see cref="RootedTreeNode"/>, whose children are the ones its child list holds.
/// </summary>
public readonly struct RootedTreeTopology : ITreeTopology<RootedTreeNode, ListChildren<RootedTreeNode>>
{
    /// <summary>Lists a node's children, in the order its child list holds them.</summary>
    /// <param name="node">The node whose children to list.</param>
    /// <returns>A view over the node's own child list, not a copy of it.</returns>
    public static ListChildren<RootedTreeNode> GetChildren(RootedTreeNode node) => new(node.Children);
}
