using DSAExperimentation.DataStructures.Capabilities.Properties;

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
// Its members are the general property map's (IPropertyMap, item 3): this is the graph tier's name for
// it, so its witnesses serve a computation with no graph too.
//
// Witnesses share their storage across copies, as IVertexSet's do.
/// <summary>A value per vertex that an algorithm keeps beside a graph, whatever its storage.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value kept per vertex.</typeparam>
public interface IVertexMap<TVertex, TValue> : IPropertyMap<TVertex, TValue>, IVertexSink<TVertex, TValue>
    where TVertex : notnull
{
}
