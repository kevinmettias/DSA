namespace DSAExperimentation.DataStructures.Graphs.Properties;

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

// The general vertex set under a chosen identity (IVertexIdentity): a hash set whose comparer is the
// witness, so which vertices count as one is in the type - StructuralIdentity is the one-argument form's,
// ReferenceIdentity makes each object its own vertex. No constructor over an existing set: a set built with
// another comparer would contradict the witness the type names.
/// <summary>A vertex set kept in a hash set, under an identity the type names.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TIdentity">Which vertices are the same vertex.</typeparam>
public readonly struct HashVertexSet<TVertex, TIdentity> : IVertexSet<TVertex>
    where TVertex : notnull
    where TIdentity : struct, IVertexIdentity<TVertex>
{
    private readonly HashSet<TVertex> _members;

    /// <summary>Creates an empty set.</summary>
    public HashVertexSet() => _members = new HashSet<TVertex>(IdentityComparer<TVertex, TIdentity>.Instance);

    /// <summary>Decides whether a vertex, under the set's identity, is in the set.</summary>
    /// <param name="vertex">The vertex to look for.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    public bool Contains(TVertex vertex) => _members.Contains(vertex);

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add.</param>
    /// <returns>true when the vertex was added; false when the set already held the same vertex.</returns>
    public bool Add(TVertex vertex) => _members.Add(vertex);

    /// <summary>Removes a vertex from the set.</summary>
    /// <param name="vertex">The vertex to remove.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    public bool Remove(TVertex vertex) => _members.Remove(vertex);

    /// <summary>Empties the set, keeping its capacity.</summary>
    public void Clear() => _members.Clear();
}
