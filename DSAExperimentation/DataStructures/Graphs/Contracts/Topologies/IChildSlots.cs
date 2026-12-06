namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// Positional children, by slot rather than by rank: slot 0 and slot 1 are the two positions of a
// binary node. That is the identity BinaryTreeChildren's compaction loses - a right-only node's
// child is BinaryTreeChildren's position 0, but it is this contract's slot 1 - which is what an
// in-order walk needs to tell "before" from "after" the node.
//
// Presence is stated beside the value rather than by a null, because a dense value vertex has no
// null to return (for TVertex = int, TVertex? is int). HasChildIn is therefore the law: it is true
// exactly when the slot holds a child, and ChildIn's value is meaningful only when it is true. A
// reference vertex still answers null for an absent slot; a value vertex answers a placeholder the
// caller must not read.
/// <summary>One binary node's children by their two positions, with presence stated beside the value.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
public interface IChildSlots<TVertex>
    where TVertex : notnull
{
    /// <summary>Reports whether a slot holds a child.</summary>
    /// <param name="slot">The slot, 0 or 1.</param>
    /// <returns>True when the slot holds a child; false when it is empty.</returns>
    bool HasChildIn(int slot);

    /// <summary>Returns the child in a slot, meaningful only when <see cref="HasChildIn"/> answers true.</summary>
    /// <param name="slot">The slot, 0 or 1.</param>
    /// <returns>The child in that slot; null for an empty slot of a reference vertex.</returns>
    TVertex? ChildIn(int slot);
}
