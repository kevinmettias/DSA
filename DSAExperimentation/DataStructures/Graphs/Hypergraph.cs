namespace DSAExperimentation.DataStructures.Graphs;

/// <summary>A finite hypergraph with arbitrary vertex sets as hyperedges.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public sealed class Hypergraph<TVertex>
    where TVertex : notnull
{
    private readonly List<HashSet<TVertex>> _edges = [];
    private readonly Dictionary<TVertex, List<int>> _incident = [];

    /// <summary>The number of hyperedges.</summary>
    public int EdgeCount => _edges.Count;

    /// <summary>The number of distinct vertices mentioned by any hyperedge.</summary>
    public int VertexCount => _incident.Count;

    /// <summary>Adds a hyperedge and returns its index.</summary>
    /// <param name="vertices">The member vertices.</param>
    /// <returns>The new hyperedge index.</returns>
    public int AddEdge(IEnumerable<TVertex> vertices)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        var edge = new HashSet<TVertex>(vertices);
        var index = _edges.Count;
        _edges.Add(edge);

        foreach (var vertex in edge)
        {
            if (!_incident.TryGetValue(vertex, out var incident))
            {
                incident = [];
                _incident[vertex] = incident;
            }

            incident.Add(index);
        }

        return index;
    }

    /// <summary>The hyperedge indices incident to a vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The incident edge indices.</returns>
    public IReadOnlyList<int> IncidentEdges(TVertex vertex) =>
        _incident.TryGetValue(vertex, out var incident) ? incident : [];

    /// <summary>The vertices of a hyperedge.</summary>
    /// <param name="edgeIndex">The edge index.</param>
    /// <returns>The member vertices.</returns>
    public IReadOnlyCollection<TVertex> VerticesOf(int edgeIndex) => _edges[edgeIndex];
}
