namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The one left-then-right compaction of a binary vertex's two ordered slots (ARCHITECTURE 3.2):
// ChildSlotsChildren and BinaryTreeChildren both present it, so the two views cannot come to
// disagree on order, count, or the out-of-range exception. Presence is asked before the read, so
// a value vertex's absent slot is never followed.
internal static class ChildSlotCompaction<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    private const string PresenceLawMessage = "A slot view answered HasChildIn true and ChildIn null.";

    internal static int Count(TSlots slots) =>
        (slots.HasChildIn(BinaryChildSlot.Left) ? 1 : 0) + (slots.HasChildIn(BinaryChildSlot.Right) ? 1 : 0);

    internal static TVertex Get(TSlots slots, int index)
    {
        if (slots.HasChildIn(BinaryChildSlot.Left))
        {
            if (index == 0)
            {
                return Present(slots, BinaryChildSlot.Left);
            }

            index--;
        }

        if (slots.HasChildIn(BinaryChildSlot.Right) && index == 0)
        {
            return Present(slots, BinaryChildSlot.Right);
        }

        throw new IndexOutOfRangeException();
    }

    // Presence was just established, so the read is the child; a witness that answers otherwise
    // breaks the contract's law.
    private static TVertex Present(TSlots slots, int slot) =>
        slots.ChildIn(slot) is { } child ? child : MissingChild();

    private static TVertex MissingChild() => throw new InvalidOperationException(PresenceLawMessage);
}
