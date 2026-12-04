using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

// The one bridge from a slots witness to every n-ary engine: slot 0 before slot 1, absent slots
// skipped, which is exactly BinaryTreeChildren's order on the same node. A slots witness therefore
// feeds the existing IChildren-based walks unchanged while an in-order walk reads the same slots
// through IChildSlots and keeps the position the compaction drops.
/// <summary>A slot view seen as the compacted children the n-ary engines take, slot 0 before slot 1.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slot witness to compact.</typeparam>
public readonly struct ChildSlotsChildren<TVertex, TSlots>(TSlots slots) : IChildren<TVertex>
    where TVertex : notnull
    where TSlots : struct, IChildSlots<TVertex>
{
    public int Count => (slots.ChildIn(0) is null ? 0 : 1) + (slots.ChildIn(1) is null ? 0 : 1);

    public TVertex Get(int index)
    {
        if (slots.ChildIn(0) is { } left)
        {
            if (index == 0)
            {
                return left;
            }

            index--;
        }

        if (slots.ChildIn(1) is { } right && index == 0)
        {
            return right;
        }

        throw new IndexOutOfRangeException();
    }
}
