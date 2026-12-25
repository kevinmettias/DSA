namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>A vertex known by its number in a dense universe.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TVertices">The universe that numbers them.</typeparam>
/// <param name="vertices">The universe.</param>
public readonly struct DenseKeying<TVertex, TVertices>(TVertices vertices) : IFrontierKeying<TVertex, int>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private readonly TVertices _vertices = vertices;

    /// <inheritdoc/>
    public int KeyOf(TVertex vertex) => _vertices.IndexOf(vertex);

    /// <inheritdoc/>
    public TVertex VertexOf(int key) => _vertices.VertexAt(key);
}
