namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

/// <summary>Makes the slot view of each vertex with left and right in each other's place.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slots as they are.</typeparam>
/// <typeparam name="TSource">Makes them.</typeparam>
/// <param name="source">What makes each vertex's own slots.</param>
public readonly struct MirroredSlotsSource<TVertex, TSlots, TSource>(TSource source)
    : IBinaryChildSlotsSource<TVertex, MirroredSlots<TVertex, TSlots>>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
{
    /// <inheritdoc/>
    public MirroredSlots<TVertex, TSlots> SlotsOf(TVertex vertex) => new(source.SlotsOf(vertex));
}
