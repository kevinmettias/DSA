using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The library's own hash table as a vertex map (program S, R5's associative prerequisite): HashMap - separate
// chaining, a run-time equality comparer - under the property-map contract the Dictionary-backed, dense and
// stamped maps already satisfy, so the realizations can be verified and compared at one boundary: a
// chained table written here, the platform's table, and direct addressing. Every consumer of a vertex map
// or a property map (a memo, a distance table) can now run over it unchanged.
//
// It is a witness over the map, as HashVertexMap is over a Dictionary, rather than HashMap declaring the
// contract itself: IPropertyMap requires keys that are not null and HashMap admits any key, so declaring it
// would constrain every generic caller of HashMap - the LeetCode tier among them, which the owner has
// deferred. The forwarding is part of this arm's cost (ARCHITECTURE 21.10). Copies share the map; the
// default value holds none and throws on first use.
/// <summary>A value per vertex kept in the library's chained hash map.</summary>
/// <typeparam name="TVertex">The vertex type, compared by the map's equality comparer.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
public readonly struct HashMapVertexMap<TVertex, TValue> : IVertexMap<TVertex, TValue>
    where TVertex : notnull
{
    private readonly HashMap<TVertex, TValue> _values;

    /// <summary>Creates a map with no value set, comparing vertices by their own equality.</summary>
    public HashMapVertexMap() => _values = new();

    /// <summary>Creates a map over an existing hash map, which it reads and changes in place.</summary>
    /// <param name="values">The hash map holding the values, with whatever equality comparer it was built with.</param>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is null.</exception>
    public HashMapVertexMap(HashMap<TVertex, TValue> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        _values = values;
    }

    /// <inheritdoc/>
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value) => _values.TryGetValue(vertex, out value);

    /// <inheritdoc/>
    public void Set(TVertex vertex, TValue value) => _values.Set(vertex, value);

    /// <inheritdoc/>
    public void Clear() => _values.Clear();
}
