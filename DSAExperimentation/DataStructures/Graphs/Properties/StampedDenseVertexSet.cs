namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The dense vertex set for an algorithm run many times over one universe - a search from every vertex,
// a per-query visited set: a vertex is a member while its slot holds the current generation's stamp, so
// Clear advances the generation in O(1) instead of wiping the array, and the same set serves every run
// with no reallocation and no O(n) reset. When the generation would overflow, Clear wipes the stamps
// once and starts again. Copies share the stamps and the generation; the default value holds neither.
/// <summary>A dense vertex set whose Clear is O(1) amortized, by generation stamps, for reuse across runs.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TVertices">The dense universe that numbers the vertices.</typeparam>
public readonly struct StampedDenseVertexSet<TVertex, TVertices> : IVertexSet<TVertex>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private const int NoStamp = 0;

    private readonly TVertices _vertices;
    private readonly int[] _stamps;
    private readonly Generation _generation;

    /// <summary>Creates an empty set over a dense universe.</summary>
    /// <param name="vertices">The universe whose indices number the set's slots.</param>
    public StampedDenseVertexSet(TVertices vertices)
    {
        _vertices = vertices;
        _stamps = new int[vertices.Count];
        _generation = new Generation();
    }

    /// <summary>Decides whether a vertex is in the set.</summary>
    /// <param name="vertex">The vertex to look for, a member of the universe.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    public bool Contains(TVertex vertex) => _stamps[_vertices.IndexOf(vertex)] == _generation.Current;

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add, a member of the universe.</param>
    /// <returns>true when the vertex was added; false when it was already in the set.</returns>
    public bool Add(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (_stamps[index] == _generation.Current)
        {
            return false;
        }

        _stamps[index] = _generation.Current;
        return true;
    }

    /// <summary>Removes a vertex from the set.</summary>
    /// <param name="vertex">The vertex to remove, a member of the universe.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    public bool Remove(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (_stamps[index] != _generation.Current)
        {
            return false;
        }

        _stamps[index] = NoStamp;
        return true;
    }

    /// <summary>
    /// Empties the set by advancing the generation: O(1), except when the generation wraps and the stamps are
    /// wiped in O(n).
    /// </summary>
    public void Clear() => _generation.Advance(_stamps);
}
