using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// A property map, in the sense of the Boost Graph Library: per-vertex state an algorithm keeps
// beside a graph, stated apart from how it is stored. This is the boolean property - a set of
// vertices - the state a walk's visited check, a fold's recursion path or a search's settled set
// needs. Whether membership is a hash lookup or one slot of a dense array is the witness's choice:
// HashVertexSet serves any vertex type, DenseVertexSet serves a universe whose index is the vertex's
// own identity (IDenseVertices) and pays no hash and no entry per vertex.
//
// Witnesses are structs whose state lives behind a reference, so copies share one set: an algorithm
// threads the set by value through its recursion and every copy sees every addition, and the set is a
// struct type argument, so each call is a constrained call the JIT can inline.
//
// Its members are the general key set's (IPropertySet, item 3): this is the graph tier's name for it.
/// <summary>A set of vertices an algorithm keeps beside a graph, whatever its storage.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public interface IVertexSet<TVertex> : IPropertySet<TVertex>
    where TVertex : notnull
{
}
