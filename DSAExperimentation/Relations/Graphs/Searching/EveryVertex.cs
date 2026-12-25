namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>A search of every vertex the starts reach, each ordered by what its way is worth.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
public readonly struct EveryVertex<TVertex, TValue> : ISearchKey<TVertex, TValue, TValue>, ISearchVisitor<TVertex, TValue>
{
    /// <inheritdoc/>
    public TValue KeyOf(TVertex vertex, TValue value) => value;

    /// <inheritdoc/>
    public bool Visit(TVertex vertex, TValue value) => true;
}
