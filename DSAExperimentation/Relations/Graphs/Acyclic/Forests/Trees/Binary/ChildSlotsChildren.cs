namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The one bridge from a slots witness to every n-ary engine: slot 0 before slot 1, absent slots
// skipped, which is exactly BinaryTreeChildren's order on the same node. A slots witness therefore
// feeds the existing IChildren-based walks unchanged while an in-order walk reads the same slots
// through IBinaryChildSlots and keeps the position the compaction drops. Presence is asked first, so the
// bridge serves a reference vertex and a dense value vertex alike; the compaction itself is
// ChildSlotCompaction's one implementation.
/// <summary>A slot view seen as the compacted children the n-ary engines take, slot 0 before slot 1.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slot witness to compact.</typeparam>
public readonly struct ChildSlotsChildren<TVertex, TSlots>(TSlots slots) : IChildren<TVertex>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    /// <inheritdoc/>
    public int Count => ChildSlotCompaction<TVertex, TSlots>.Count(slots);

    /// <inheritdoc/>
    public TVertex Get(int index) => ChildSlotCompaction<TVertex, TSlots>.Get(slots, index);
}
