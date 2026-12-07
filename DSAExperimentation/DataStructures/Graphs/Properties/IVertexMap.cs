using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The valued property map: a value per vertex - a distance, a memoized fold result, a predecessor -
// stated apart from its storage, as IVertexSet states the boolean one. HashVertexMap serves any vertex
// type; DenseVertexMap serves a dense universe with one array slot per vertex. A vertex that was never
// set has no value, which is distinct from holding the value type's default: a distance table must tell
// "unreached" from "reached at zero".
//
// It is retained storage over IVertexSink: after Set(v, x), TryGetValue(v) finds x until v is set
// again or the map is cleared - the law VertexPropertyMapContractTests holds every map to against a
// dictionary. A computation that only writes asks for the sink instead, which promises no reads.
//
// Witnesses share their storage across copies, as IVertexSet's do.
/// <summary>A value per vertex that an algorithm keeps beside a graph, whatever its storage.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
public interface IVertexMap<TVertex, TValue> : IVertexSink<TVertex, TValue>
    where TVertex : notnull
{
    /// <summary>Reads the value last set for a vertex since the map was last cleared.</summary>
    /// <param name="vertex">The vertex to look up.</param>
    /// <param name="value">The vertex's value when one was set; otherwise the value type's default.</param>
    /// <returns>true when a value was set for the vertex; otherwise false.</returns>
    bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value);

    /// <summary>Unsets every vertex, so the map can be reused by a later run of an algorithm without reallocating.</summary>
    void Clear();
}
