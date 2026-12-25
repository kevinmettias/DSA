namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Mirrors GridTopology exactly: a one-line witness over a node type that already
// carries everything GetChildren needs. It claims ITreeTopology (unique ancestry, no
// sharing), and the claim is the caller's precondition, not something the node keeps:
// Left and Right are public setters, so a caller can hang one node under two parents or
// close a cycle (D15). A tree BinaryTreeForm.ToBinaryTreeNode built is valid when built,
// since the form was validated, and stays valid only while each later assignment keeps it
// so; a hand-wired BinaryTreeNode holds it only when its builder did, as SlotTreeSuccessors
// words the same promise (ARCHITECTURE.md §21.7: a validation lasts while what it checked
// cannot change).
/// <summary>
/// The tree topology over <see cref="BinaryTreeNode{TValue}"/>, giving a node's non-null Left and Right.
/// </summary>
public readonly struct BinaryTreeTopology<TValue> : ITreeTopology<BinaryTreeNode<TValue>, BinaryTreeChildren<TValue>>
{
    /// <summary>Returns a node's present children, left before right.</summary>
    /// <param name="node">The node whose children to return.</param>
    /// <returns>A view of the node's non-null Left and Right, in that order.</returns>
    public static BinaryTreeChildren<TValue> GetChildren(BinaryTreeNode<TValue> node) => new(node);
}
