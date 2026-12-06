using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The reverse question to ISuccessors: given a vertex, which vertices lead to it. It promises that
// the view holds exactly the vertices whose successors include the vertex - a law stated against the
// forward relation, not a second list that must be kept in step by hand.
/// <summary>Says, for any vertex, which vertices have an edge to it.</summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TParents">The view over one vertex's predecessors.</typeparam>
public interface IPredecessors<TVertex, TParents>
    where TVertex : notnull
    where TParents : struct, IChildren<TVertex>
{
    /// <summary>Returns the vertices with an edge to a vertex, in the reverse witness's own order.</summary>
    /// <param name="vertex">The vertex whose predecessors to return.</param>
    /// <returns>A view of the vertex's predecessors.</returns>
    TParents Predecessors(TVertex vertex);
}
