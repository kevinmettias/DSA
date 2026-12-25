namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>A search that ends when it takes one vertex, with nothing known of the way there.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">What a way to a vertex is worth.</typeparam>
/// <param name="target">The vertex.</param>
public readonly struct UntilVertex<TVertex, TValue>(TVertex target)
    : ISearchKey<TVertex, TValue, TValue>, ISearchVisitor<TVertex, TValue>
{
    private readonly TVertex _target = target;

    /// <inheritdoc/>
    public TValue KeyOf(TVertex vertex, TValue value) => value;

    /// <inheritdoc/>
    public bool Visit(TVertex vertex, TValue value) => !EqualityComparer<TVertex>.Default.Equals(vertex, _target);
}
