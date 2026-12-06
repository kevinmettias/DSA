using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// A defective slot view that reports every right slot empty, dropping each right subtree: the
// negative fixture the permutation law exists to catch.
internal readonly struct RightDroppedSlots<TVertex, TSlots>(TSlots inner) : IChildSlots<TVertex>
    where TVertex : notnull
    where TSlots : struct, IChildSlots<TVertex>
{
    public bool HasChildIn(int slot) => slot == 0 && inner.HasChildIn(0);

    public TVertex? ChildIn(int slot) => inner.ChildIn(slot);
}
