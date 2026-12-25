namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// A vertex's two slots in the dedicated right-to-left binary tree: slot 0 the left child and slot 1 the right,
// -1 where there is none, which HasChildIn reports as absent; any other slot is refused.
/// <summary>One vertex's left and right slots in the dedicated right-to-left binary tree.</summary>
/// <param name="left">The left child, or -1.</param>
/// <param name="right">The right child, or -1.</param>
public readonly struct RightToLeftBinarySlots(int left, int right) : IBinaryChildSlots<int>
{
    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) >= 0;

    /// <inheritdoc/>
    public int ChildIn(int slot) => slot switch
    {
        BinaryChildSlot.Left => left,
        BinaryChildSlot.Right => right,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, BinaryChildSlotConstants.OutsideTwoSlotsMessage),
    };
}
