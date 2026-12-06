namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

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
/// <summary>A set of vertices an algorithm keeps beside a graph, whatever its storage.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public interface IVertexSet<TVertex>
    where TVertex : notnull
{
    /// <summary>Decides whether a vertex is in the set.</summary>
    /// <param name="vertex">The vertex to look for.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    bool Contains(TVertex vertex);

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add.</param>
    /// <returns>true when the vertex was added; false when it was already in the set.</returns>
    bool Add(TVertex vertex);

    /// <summary>Removes a vertex from the set.</summary>
    /// <param name="vertex">The vertex to remove.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    bool Remove(TVertex vertex);

    /// <summary>Empties the set, so it can be reused by a later run of an algorithm without reallocating.</summary>
    void Clear();
}
