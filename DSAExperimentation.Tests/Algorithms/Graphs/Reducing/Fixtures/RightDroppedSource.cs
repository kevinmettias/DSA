using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Makes the right-dropping slot view of each vertex, so a walk misses every right subtree.
internal readonly struct RightDroppedSource<TVertex, TSlots, TSource>(TSource inner)
    : IBinaryChildSlotsSource<TVertex, RightDroppedSlots<TVertex, TSlots>>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
{
    public RightDroppedSlots<TVertex, TSlots> SlotsOf(TVertex vertex) => new(inner.SlotsOf(vertex));
}
