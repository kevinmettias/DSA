using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

// The vertex set a dense universe earns: an index is the vertex's own identity, so membership is one
// bool slot, sized by the universe's count once, with no hash and no entry per vertex. A vertex outside
// the universe is the caller's precondition, as IDenseVertices states it. The default value holds no
// array and throws on first use.
/// <summary>A vertex set kept as one flag per vertex of a dense universe.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TVertices">The dense universe that numbers the vertices.</typeparam>
public readonly struct DenseVertexSet<TVertex, TVertices> : IVertexSet<TVertex>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private readonly TVertices _vertices;
    private readonly bool[] _members;

    /// <summary>Creates an empty set over a dense universe.</summary>
    /// <param name="vertices">The universe whose indices number the set's slots.</param>
    public DenseVertexSet(TVertices vertices)
    {
        _vertices = vertices;
        _members = new bool[vertices.Count];
    }

    /// <summary>Decides whether a vertex is in the set.</summary>
    /// <param name="vertex">The vertex to look for, a member of the universe.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    public bool Contains(TVertex vertex) => _members[_vertices.IndexOf(vertex)];

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add, a member of the universe.</param>
    /// <returns>true when the vertex was added; false when it was already in the set.</returns>
    public bool Add(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (_members[index])
        {
            return false;
        }

        _members[index] = true;
        return true;
    }

    /// <summary>Removes a vertex from the set.</summary>
    /// <param name="vertex">The vertex to remove, a member of the universe.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    public bool Remove(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (!_members[index])
        {
            return false;
        }

        _members[index] = false;
        return true;
    }

    /// <summary>Empties the set in O(n) over the universe; StampedDenseVertexSet clears in O(1).</summary>
    public void Clear() => Array.Clear(_members);
}
