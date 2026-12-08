using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// Collision resolution as a realization behind the property-map contract (program S, R5): a vertex map over
// an open-addressing table (ProbingTable), under a static identity. Beside HashVertexMap<TVertex, TValue,
// TIdentity> - the platform's chained Dictionary under the same identity witness - it changes one thing,
// chaining to linear probing in two flat arrays, so the pair isolates collision resolution and layout; the
// chained HashMapVertexMap and the direct-address DenseVertexMap complete the comparison at the same boundary.
// Copies share the table; the default value holds none and throws on first use.
/// <summary>A value per vertex kept in an open-addressing table, under an identity the type names.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
/// <typeparam name="TIdentity">Which vertices are the same vertex.</typeparam>
public readonly struct ProbingVertexMap<TVertex, TValue, TIdentity> : IVertexMap<TVertex, TValue>
    where TVertex : notnull
    where TIdentity : struct, IVertexIdentity<TVertex>
{
    private readonly ProbingTable<TVertex, TValue, TIdentity> _table;

    /// <summary>Creates a map with no value set.</summary>
    public ProbingVertexMap() => _table = new();

    /// <inheritdoc/>
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value) => _table.TryGetValue(vertex, out value);

    /// <inheritdoc/>
    public void Set(TVertex vertex, TValue value) => _table.Set(vertex, value);

    /// <inheritdoc/>
    public void Clear() => _table.Clear();
}
