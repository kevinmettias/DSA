namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The form's dense universe: node i is vertex i, so an index is the vertex's own identity (§21.9),
// which is the bijection IDenseVertices states. P2.3's universe overloads and DenseVertexSet then
// walk a derived form with an array visited set and no vertex map.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/>'s nodes as a dense vertex universe.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
public readonly struct BinaryTreeFormVertices<TValue> : IDenseVertices<int>
{
    private readonly DenseRangeVertices _vertices;

    /// <inheritdoc/>
    public int Count => _vertices.Count;

    /// <summary>Witnesses the nodes of a form.</summary>
    /// <param name="form">The form whose nodes are the universe.</param>
    public BinaryTreeFormVertices(BinaryTreeForm<TValue> form) => _vertices = new(form.Count);

    /// <inheritdoc/>
    public int VertexAt(int index) => _vertices.VertexAt(index);

    /// <inheritdoc/>
    public int IndexOf(int vertex) => _vertices.IndexOf(vertex);
}
