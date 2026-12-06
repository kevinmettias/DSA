using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;


namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

// The vertex map a dense universe earns: one value slot and one presence flag per vertex, sized by the
// universe's count once, with no hash and no entry per vertex. The flag is what tells a vertex never set
// from one set to the value type's default. A vertex outside the universe is the caller's precondition.
// The default value holds no arrays and throws on first use.
/// <summary>A value per vertex of a dense universe, kept in arrays indexed by the universe.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
/// <typeparam name="TVertices">The dense universe that numbers the vertices.</typeparam>
public readonly struct DenseVertexMap<TVertex, TValue, TVertices> : IVertexMap<TVertex, TValue>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private readonly TVertices _vertices;
    private readonly TValue[] _values;
    private readonly bool[] _present;

    /// <summary>Creates a map with no value set over a dense universe.</summary>
    /// <param name="vertices">The universe whose indices number the map's slots.</param>
    public DenseVertexMap(TVertices vertices)
    {
        _vertices = vertices;
        _values = new TValue[vertices.Count];
        _present = new bool[vertices.Count];
    }

    /// <summary>Reads the value set for a vertex.</summary>
    /// <param name="vertex">The vertex to look up, a member of the universe.</param>
    /// <param name="value">The vertex's value when one was set; otherwise the value type's default.</param>
    /// <returns>true when a value was set for the vertex; otherwise false.</returns>
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value)
    {
        var index = _vertices.IndexOf(vertex);
        value = _values[index];
        return _present[index];
    }

    /// <summary>Sets a vertex's value, replacing any value it had.</summary>
    /// <param name="vertex">The vertex whose value is set, a member of the universe.</param>
    /// <param name="value">The value to keep for the vertex.</param>
    public void Set(TVertex vertex, TValue value)
    {
        var index = _vertices.IndexOf(vertex);
        _values[index] = value;
        _present[index] = true;
    }

    /// <summary>Unsets every vertex in O(n) over the universe; StampedDenseVertexMap clears in O(1).</summary>
    public void Clear()
    {
        Array.Clear(_present);
        Array.Clear(_values);
    }
}
