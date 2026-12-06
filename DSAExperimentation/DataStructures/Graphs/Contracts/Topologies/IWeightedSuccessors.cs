using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The instance restatement of IEdgeTopology: the same question - given a vertex, which edges leave
// it - asked of a topology value instead of a topology type, so it can carry the context its edges
// depend on and a vertex can be a value. It does not refine ISuccessors and ISuccessors does not
// imply it: an edge carries data its target alone cannot, and a successor view has no slot for it.
// No tier refinement of this capability is added until an algorithm requires one.
/// <summary>Says, for any vertex, which weighted edges leave it, promising nothing about cycles.</summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TEdges">The view over one vertex's edges.</typeparam>
/// <typeparam name="TEdgeData">What each edge carries besides its target.</typeparam>
public interface IWeightedSuccessors<TVertex, TEdges, TEdgeData>
    where TVertex : notnull
    where TEdges : struct, IEdges<TVertex, TEdgeData>
{
    /// <summary>Returns the edges leaving a vertex, in the topology's own order.</summary>
    /// <param name="vertex">The vertex whose outgoing edges to return.</param>
    /// <returns>A view of the vertex's edges.</returns>
    TEdges Successors(TVertex vertex);
}
