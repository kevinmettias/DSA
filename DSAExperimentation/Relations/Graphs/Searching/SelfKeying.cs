namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>A vertex known by itself, where nothing numbers the vertices.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public readonly struct SelfKeying<TVertex> : IFrontierKeying<TVertex, TVertex>
    where TVertex : notnull
{
    /// <inheritdoc/>
    public TVertex KeyOf(TVertex vertex) => vertex;

    /// <inheritdoc/>
    public TVertex VertexOf(TVertex key) => key;
}
