using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

// Makes the mirrored slot view of each vertex, so a whole tree is walked as its mirror.
internal readonly struct MirroredSource<TVertex, TSlots, TSource>(TSource inner)
    : IBinaryChildSlotsSource<TVertex, MirroredSlots<TVertex, TSlots>>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
{
    public MirroredSlots<TVertex, TSlots> SlotsOf(TVertex vertex) => new(inner.SlotsOf(vertex));
}
