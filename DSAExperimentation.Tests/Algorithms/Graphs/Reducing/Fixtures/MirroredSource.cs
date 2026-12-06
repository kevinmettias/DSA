using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Makes the mirrored slot view of each vertex, so a whole tree is walked as its mirror.
internal readonly struct MirroredSource<TVertex, TSlots, TSource>(TSource inner)
    : IChildSlotsSource<TVertex, MirroredSlots<TVertex, TSlots>>
    where TVertex : notnull
    where TSlots : struct, IChildSlots<TVertex>
    where TSource : struct, IChildSlotsSource<TVertex, TSlots>
{
    public MirroredSlots<TVertex, TSlots> SlotsOf(TVertex vertex) => new(inner.SlotsOf(vertex));
}
