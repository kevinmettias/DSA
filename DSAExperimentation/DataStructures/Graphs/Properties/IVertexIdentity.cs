namespace DSAExperimentation.DataStructures.Graphs.Properties;

// Which vertices are the same vertex, as a witness chosen where per-vertex state is kept - as an order is
// a witness where a heap is kept - rather than whatever the vertex type's Equals happens to say (program
// B's first item; the review of cc92615f). A record's structural equality and a node's reference identity
// are both legitimate and not interchangeable: a quad tree's four equal leaves are one value and four
// nodes, and a graph-tier walk over that tree enters two vertices or five depending on which identity its
// visited set keeps. The tree tier keeps no visited set and never meets the question.
//
// The hashed property storage takes the witness as a type argument - HashVertexSet<TVertex, TIdentity>,
// HashVertexMap<TVertex, TValue, TIdentity> - so a walk's type says which identity it walks under. The
// one-argument forms keep the vertex type's own equality, StructuralIdentity's. The dense storage needs no
// witness: its identity is the universe's index (IDenseVertices.IndexOf).
//
// Static members, as the order witnesses' are: the witness is a type, not an instance, and its calls are
// direct once the storage is specialized.
/// <summary>Decides which vertices are the same vertex, and hashes consistently with that.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public interface IVertexIdentity<TVertex>
    where TVertex : notnull
{
    /// <summary>Decides whether two vertices are the same vertex.</summary>
    /// <param name="left">One vertex.</param>
    /// <param name="right">The other vertex.</param>
    /// <returns>True when they are the same vertex under this identity.</returns>
    static abstract bool Same(TVertex left, TVertex right);

    /// <summary>Hashes a vertex, equal for any two vertices <see cref="Same"/> calls the same.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its hash under this identity.</returns>
    static abstract int HashOf(TVertex vertex);
}
