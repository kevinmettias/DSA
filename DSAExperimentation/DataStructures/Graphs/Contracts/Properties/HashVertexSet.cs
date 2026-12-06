namespace DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

// The general vertex set: a hash set, for any vertex type with equality and a hash. The default value
// holds no set and throws on first use; build one with new() or over an existing set.
/// <summary>A vertex set kept in a hash set.</summary>
/// <typeparam name="TVertex">The vertex type, compared by its own equality and hash.</typeparam>
public readonly struct HashVertexSet<TVertex> : IVertexSet<TVertex>
    where TVertex : notnull
{
    private readonly HashSet<TVertex> _members;

    /// <summary>Creates an empty set.</summary>
    public HashVertexSet() => _members = [];

    /// <summary>Creates a set over an existing hash set, which it reads and changes in place.</summary>
    /// <param name="members">The hash set holding the members.</param>
    public HashVertexSet(HashSet<TVertex> members) => _members = members;

    /// <summary>Decides whether a vertex is in the set.</summary>
    /// <param name="vertex">The vertex to look for.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    public bool Contains(TVertex vertex) => _members.Contains(vertex);

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add.</param>
    /// <returns>true when the vertex was added; false when it was already in the set.</returns>
    public bool Add(TVertex vertex) => _members.Add(vertex);

    /// <summary>Removes a vertex from the set.</summary>
    /// <param name="vertex">The vertex to remove.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    public bool Remove(TVertex vertex) => _members.Remove(vertex);

    /// <summary>Empties the set, keeping its capacity.</summary>
    public void Clear() => _members.Clear();
}
