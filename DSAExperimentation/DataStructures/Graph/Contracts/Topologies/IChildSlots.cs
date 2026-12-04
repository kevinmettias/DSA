namespace DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

// Positional children, by slot rather than by rank: slot 0 and slot 1 are the two positions of a
// binary node, and a missing child is null. That is the identity BinaryTreeChildren's compaction
// loses - a right-only node's child is BinaryTreeChildren's position 0, but it is this contract's
// slot 1 - which is what an in-order walk needs to tell "before" from "after" the node.
/// <summary>One binary node's children by their two positions, a missing child null.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
public interface IChildSlots<TVertex>
    where TVertex : notnull
{
    /// <summary>Returns the child in a slot, or null when the slot is empty.</summary>
    /// <param name="slot">The slot, 0 or 1.</param>
    /// <returns>The child in that slot, or null.</returns>
    TVertex? ChildIn(int slot);
}
