using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Makes the right-dropping slot view of each vertex, so a walk misses every right subtree.
internal readonly struct RightDroppedSource<TVertex, TSlots, TSource>(TSource inner)
    : IChildSlotsSource<TVertex, RightDroppedSlots<TVertex, TSlots>>
    where TVertex : notnull
    where TSlots : struct, IChildSlots<TVertex>
    where TSource : struct, IChildSlotsSource<TVertex, TSlots>
{
    public RightDroppedSlots<TVertex, TSlots> SlotsOf(TVertex vertex) => new(inner.SlotsOf(vertex));
}
