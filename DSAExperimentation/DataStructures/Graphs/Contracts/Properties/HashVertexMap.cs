using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

// The general vertex map: a dictionary, for any vertex type with equality and a hash. The default value
// holds no dictionary and throws on first use; build one with new() or over an existing dictionary.
/// <summary>A value per vertex kept in a dictionary.</summary>
/// <typeparam name="TVertex">The vertex type, compared by its own equality and hash.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
public readonly struct HashVertexMap<TVertex, TValue> : IVertexMap<TVertex, TValue>
    where TVertex : notnull
{
    private readonly Dictionary<TVertex, TValue> _values;

    /// <summary>Creates a map with no value set.</summary>
    public HashVertexMap() => _values = [];

    /// <summary>Creates a map over an existing dictionary, which it reads and changes in place.</summary>
    /// <param name="values">The dictionary holding the values.</param>
    public HashVertexMap(Dictionary<TVertex, TValue> values) => _values = values;

    /// <summary>The dictionary holding the values, for a caller that wants the result in that form.</summary>
    public Dictionary<TVertex, TValue> Values => _values;

    /// <summary>Reads the value set for a vertex.</summary>
    /// <param name="vertex">The vertex to look up.</param>
    /// <param name="value">The vertex's value when one was set; otherwise the value type's default.</param>
    /// <returns>true when a value was set for the vertex; otherwise false.</returns>
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value) => _values.TryGetValue(vertex, out value);

    /// <summary>Sets a vertex's value, replacing any value it had.</summary>
    /// <param name="vertex">The vertex whose value is set.</param>
    /// <param name="value">The value to keep for the vertex.</param>
    public void Set(TVertex vertex, TValue value) => _values[vertex] = value;

    /// <summary>Unsets every vertex, keeping the dictionary's capacity.</summary>
    public void Clear() => _values.Clear();
}
