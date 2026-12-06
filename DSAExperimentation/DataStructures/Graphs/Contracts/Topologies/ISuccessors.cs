using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The instance-member counterpart of IGraphTopology: the same one question - given a
// vertex, what is adjacent to it - asked of a topology value instead of a topology
// type. A static witness is fixed by type and carries no state, so a topology whose
// adjacency depends on context (a grid's board, an array a vertex indexes, a node's
// mutable distance) has to push that context into every vertex or into a static field.
// An instance member lets the topology hold the context itself, and a struct type
// holding no references is as cheap to pass as the static witness it replaces.
//
// The vertex is TVertex, constrained only to notnull: unlike IGraphTopology, which
// keeps TNode : class so a node's identity is its address, this contract admits a value
// vertex, whose identity is EqualityComparer<TVertex>.Default. An instance member on a
// struct type argument is a constrained direct call, exactly as a static abstract one
// is, and IStateSpace is the repository's existing instance contract over a struct
// witness.
/// <summary>
/// Says, for any vertex, which vertices it has edges to, promising nothing about cycles or shared descendants.
/// </summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's adjacent vertices.</typeparam>
public interface ISuccessors<TVertex, TChildren>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
{
    /// <summary>Returns the vertices a vertex has edges to, in the topology's own order.</summary>
    /// <param name="vertex">The vertex whose successors to return.</param>
    /// <returns>A view of the vertex's successors.</returns>
    TChildren Successors(TVertex vertex);
}
