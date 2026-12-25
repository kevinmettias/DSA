namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Positional children, by slot rather than by rank: slot 0 and slot 1 are the two positions of a
// binary node. That is the identity BinaryTreeChildren's compaction loses - a right-only node's
// child is BinaryTreeChildren's position 0, but it is this contract's slot 1 - which is what an
// in-order walk needs to tell "before" from "after" the node.
//
// This contract promises access only: it says a vertex has at most two positional slots, not that
// following them reaches a tree. Acyclicity and unique ancestry are mathematical guarantees a caller
// supplies separately (for example through a validated ITreeTopology or IBinaryTree witness); a
// cyclic graph whose vertices satisfy this interface is legal here and makes a recursive consumer
// that assumes a tree overflow. Consumers that trust a tree state that trusted precondition.
//
// Presence is stated beside the value rather than by a null, because a dense value vertex has no
// null to return (for TVertex = int, TVertex? is int). HasChildIn is therefore the law: it is true
// exactly when the slot holds a child, and ChildIn's value is meaningful only when it is true. A
// reference vertex still answers null for an absent slot; a value vertex answers a placeholder the
// caller must not read.
//
// Binary by contract, not by documentation alone (AR2.3, owner 2026-12-06): the name says so, the two
// positions are BinaryChildSlot.Left and BinaryChildSlot.Right, and every implementer refuses any other
// slot with ArgumentOutOfRangeException, which BinaryChildSlotsContractTests holds each of them to. It
// is not a general positional contract: none exists until a consumer needs one (the owner's AR2.2).
/// <summary>One binary node's children by their two positions, with presence stated beside the value.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
public interface IBinaryChildSlots<TVertex>
    where TVertex : notnull
{
    /// <summary>Reports whether a slot holds a child.</summary>
    /// <param name="slot">The slot, <see cref="BinaryChildSlot.Left"/> or <see cref="BinaryChildSlot.Right"/>.</param>
    /// <returns>True when the slot holds a child; false when it is empty.</returns>
    bool HasChildIn(int slot);

    /// <summary>Returns the child in a slot, meaningful only when <see cref="HasChildIn"/> answers true.</summary>
    /// <param name="slot">The slot, <see cref="BinaryChildSlot.Left"/> or <see cref="BinaryChildSlot.Right"/>.</param>
    /// <returns>The child in that slot; null for an empty slot of a reference vertex.</returns>
    TVertex? ChildIn(int slot);
}
