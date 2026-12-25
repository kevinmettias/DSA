using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

// Reads the child in a slot whose HasChildIn has answered true - IBinaryChildSlots' law - and fails loudly
// if the witness breaks it, rather than let a test helper skip a subtree in silence.
internal static class SlotReads
{
    private const string PresenceLawMessage = "A test read a slot whose HasChildIn answered true and whose ChildIn answered null.";

    internal static TVertex ChildIn<TVertex, TSlots>(TSlots slots, int slot)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex> =>
        slots.ChildIn(slot) is { } child ? child : MissingChild<TVertex>();

    private static TVertex MissingChild<TVertex>() => throw new InvalidOperationException(PresenceLawMessage);
}
