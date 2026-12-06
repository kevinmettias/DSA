using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The adapter that carries any static weighted witness onto the instance shape, as StaticGraphSuccessors
// carries any static successor witness. It holds nothing: the topology is the type, and the forward
// call inlines into the caller's instantiation.
/// <summary>A static edge-topology witness seen as an instance weighted successor value.</summary>
/// <typeparam name="TTopology">The static witness to carry.</typeparam>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TEdges">The view over one vertex's weighted edges.</typeparam>
/// <typeparam name="TEdgeData">What each edge carries besides its target.</typeparam>
public readonly struct StaticWeightedSuccessors<TTopology, TVertex, TEdges, TEdgeData>
    : IWeightedSuccessors<TVertex, TEdges, TEdgeData>
    where TTopology : struct, IEdgeTopology<TVertex, TEdges, TEdgeData>
    where TVertex : class
    where TEdges : struct, IEdges<TVertex, TEdgeData>
{
    /// <inheritdoc/>
    public TEdges Successors(TVertex vertex) => TTopology.GetEdges(vertex);
}
