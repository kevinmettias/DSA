namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// The ids a parent array indexes, as a dense universe: id i is the vertex at index i, so the
// bijection IDenseVertices states is the identity, and a visited set over a parent-array walk is a
// bool array with no map entry.
/// <summary>The node ids a parent array indexes, as a dense vertex universe.</summary>
public readonly struct ParentArrayVertices : IDenseVertices<int>
{
    private readonly DenseRangeVertices _vertices;

    /// <inheritdoc/>
    public int Count => _vertices.Count;

    /// <summary>Witnesses the ids one entry per node of a parent array.</summary>
    /// <param name="parent">The parent array whose ids are the universe.</param>
    public ParentArrayVertices(IReadOnlyList<int> parent) => _vertices = new(parent.Count);

    /// <inheritdoc/>
    public int VertexAt(int index) => _vertices.VertexAt(index);

    /// <inheritdoc/>
    public int IndexOf(int vertex) => _vertices.IndexOf(vertex);
}
