using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A vertex of a binary bounded tree by its two slots: slot 0 is position 0, slot 1 position 1, -1 where empty.
// The arity is bound to two by the type, so a bounded tree of any other arity has no slots view.
/// <summary>One vertex's left and right slots in a bounded tree of binary arity.</summary>
/// <param name="tree">The tree.</param>
/// <param name="vertex">The vertex.</param>
public readonly struct BoundedTreeSlots(BoundedTree<BinaryArity> tree, int vertex) : IBinaryChildSlots<int>
{
    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) >= 0;

    /// <inheritdoc/>
    public int ChildIn(int slot)
    {
        if (slot is not (BinaryChildSlot.Left or BinaryChildSlot.Right))
        {
            throw new ArgumentOutOfRangeException(nameof(slot), slot, BinaryChildSlotConstants.OutsideTwoSlotsMessage);
        }

        return tree.ChildAt(vertex, slot);
    }
}
