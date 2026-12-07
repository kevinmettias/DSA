using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The dense vertex map for an algorithm run many times over one universe: a vertex has a value while its
// slot holds the current generation's stamp, so Clear advances the generation in O(1) and a later run
// reuses the arrays as they stand - a stale value is simply not current. As StampedDenseVertexSet does,
// it wipes the stamps once when the generation would overflow. Copies share the arrays and the
// generation; the default value holds none of them.
//
// Two resets, logical and physical. Clear is logical: it makes every value unreadable but leaves it in
// the array until a later Set overwrites it, so a reference-typed value stays reachable - kept alive -
// after the run that set it. It is O(1) amortized, not always: once every int.MaxValue - 1 clears the
// generation wraps and Generation.Advance wipes the stamps, O(n). ClearAndRelease is physical: it
// unsets every vertex as Clear does and also drops the values, so nothing the map held stays alive
// through it - O(n) when the value type holds references, and no more than Clear otherwise, since a
// value with no reference keeps nothing alive. A caller reusing the map across runs clears; one
// finished with large or owning values, or about to hold the map idle, releases.
/// <summary>A dense vertex map whose Clear is O(1) amortized, by generation stamps, for reuse across runs.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
/// <typeparam name="TVertices">The dense universe that numbers the vertices.</typeparam>
public readonly struct StampedDenseVertexMap<TVertex, TValue, TVertices> : IVertexMap<TVertex, TValue>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private readonly TVertices _vertices;
    private readonly TValue[] _values;
    private readonly int[] _stamps;
    private readonly Generation _generation;

    /// <summary>Creates a map with no value set over a dense universe.</summary>
    /// <param name="vertices">The universe whose indices number the map's slots.</param>
    public StampedDenseVertexMap(TVertices vertices)
    {
        _vertices = vertices;
        _values = new TValue[vertices.Count];
        _stamps = new int[vertices.Count];
        _generation = new Generation();
    }

    /// <summary>Reads the value set for a vertex in the current generation.</summary>
    /// <param name="vertex">The vertex to look up, a member of the universe.</param>
    /// <param name="value">The vertex's value when one was set since the last Clear; otherwise the value type's default.</param>
    /// <returns>true when a value was set for the vertex since the last Clear; otherwise false.</returns>
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value)
    {
        var index = _vertices.IndexOf(vertex);

        if (_stamps[index] != _generation.Current)
        {
            value = default;
            return false;
        }

        value = _values[index];
        return true;
    }

    /// <summary>Sets a vertex's value, replacing any value it had.</summary>
    /// <param name="vertex">The vertex whose value is set, a member of the universe.</param>
    /// <param name="value">The value to keep for the vertex.</param>
    public void Set(TVertex vertex, TValue value)
    {
        var index = _vertices.IndexOf(vertex);
        _values[index] = value;
        _stamps[index] = _generation.Current;
    }

    /// <summary>
    /// Unsets every vertex by advancing the generation: O(1), except when the generation wraps and the stamps
    /// are wiped in O(n). The values stay in place, unreadable, until overwritten.
    /// </summary>
    public void Clear() => _generation.Advance(_stamps);

    /// <summary>
    /// Unsets every vertex and drops the values the map held, so none stays reachable through it: O(n) when
    /// the value type holds references, otherwise the same as <see cref="Clear"/>.
    /// </summary>
    public void ClearAndRelease()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<TValue>())
        {
            Array.Clear(_values);
        }

        _generation.Advance(_stamps);
    }
}
