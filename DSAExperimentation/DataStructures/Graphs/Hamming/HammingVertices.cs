using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Hamming;

// The value representation as a dense vertex universe: a string's rank is its own index, so a walk's
// visited set is a bool array and no vertex is hashed. A value the representation does not rank is not
// a vertex of the graph, and IndexOf answers -1 for it, as GridVertices does for a blocked cell.
/// <summary>The strings a Hamming representation ranks, as a dense vertex universe.</summary>
public readonly struct HammingVertices : IDenseVertices<string>
{
    private readonly HammingValues _values;

    /// <inheritdoc/>
    public int Count => _values.Count;

    /// <summary>Witnesses a value representation as a dense vertex universe.</summary>
    /// <param name="values">The representation whose strings the universe ranks.</param>
    public HammingVertices(HammingValues values) => _values = values;

    /// <inheritdoc/>
    public string VertexAt(int index) => _values.ValueAt(index);

    /// <inheritdoc/>
    public int IndexOf(string vertex) => _values.TryRankOf(vertex, out var rank) ? rank : -1;
}
