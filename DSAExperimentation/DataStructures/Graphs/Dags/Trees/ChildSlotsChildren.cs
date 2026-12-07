namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// The one bridge from a slots witness to every n-ary engine: slot 0 before slot 1, absent slots
// skipped, which is exactly BinaryTreeChildren's order on the same node. A slots witness therefore
// feeds the existing IChildren-based walks unchanged while an in-order walk reads the same slots
// through IBinaryChildSlots and keeps the position the compaction drops. Presence is asked first, so the
// bridge serves a reference vertex and a dense value vertex alike.
/// <summary>A slot view seen as the compacted children the n-ary engines take, slot 0 before slot 1.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slot witness to compact.</typeparam>
public readonly struct ChildSlotsChildren<TVertex, TSlots>(TSlots slots) : IChildren<TVertex>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    private const string PresenceLawMessage = "A slot view answered HasChildIn true and ChildIn null.";

    /// <inheritdoc/>
    public int Count => (slots.HasChildIn(BinaryChildSlot.Left) ? 1 : 0) + (slots.HasChildIn(BinaryChildSlot.Right) ? 1 : 0);

    public TVertex Get(int index)
    {
        if (slots.HasChildIn(BinaryChildSlot.Left))
        {
            if (index == 0)
            {
                return Present(BinaryChildSlot.Left);
            }

            index--;
        }

        if (slots.HasChildIn(BinaryChildSlot.Right) && index == 0)
        {
            return Present(BinaryChildSlot.Right);
        }

        throw new IndexOutOfRangeException();
    }

    // Presence was just established, so the read is the child; a witness that answers otherwise
    // breaks the contract's law.
    private TVertex Present(int slot) =>
        slots.ChildIn(slot) is { } child ? child : MissingChild();

    private TVertex MissingChild() => throw new InvalidOperationException(PresenceLawMessage);
}
