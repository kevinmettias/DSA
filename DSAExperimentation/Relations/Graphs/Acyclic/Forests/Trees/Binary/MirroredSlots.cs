namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Left and right change places, and nothing else does: the two answers of a vertex are read from the other slot. A walk that
// goes to the left slot first goes to the right one, so in-order over these slots is in-order backwards, and a binary
// search tree gives its keys from the largest down.
/// <summary>One vertex's two slots, each in the place of the other.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slots as they are.</typeparam>
/// <param name="slots">The vertex's own slots.</param>
public readonly struct MirroredSlots<TVertex, TSlots>(TSlots slots) : IBinaryChildSlots<TVertex>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    /// <inheritdoc/>
    public bool HasChildIn(int slot) => slots.HasChildIn(BinaryChildSlot.Right - slot);

    /// <inheritdoc/>
    public TVertex? ChildIn(int slot) => slots.ChildIn(BinaryChildSlot.Right - slot);
}
