using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The bridge from the weighted capability to every engine that only asks for targets: keeps each
// edge's target and drops its data through EdgeTargets, so an unweighted walk answers over a
// weighted topology with no second adjacency to keep in step.
/// <summary>A weighted successor value seen as a plain successor value, each edge's data dropped.</summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TWeighted">The weighted successor value to project.</typeparam>
/// <typeparam name="TEdges">The view over one vertex's weighted edges.</typeparam>
/// <typeparam name="TEdgeData">What each edge carries besides its target.</typeparam>
public readonly struct WeightedSuccessorsAsSuccessors<TVertex, TWeighted, TEdges, TEdgeData>
    : ISuccessors<TVertex, EdgeTargets<TVertex, TEdgeData, TEdges>>
    where TVertex : notnull
    where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TEdgeData>
    where TEdges : struct, IEdges<TVertex, TEdgeData>
{
    private readonly TWeighted _weighted;

    /// <summary>Projects a weighted successor value onto the plain successor capability.</summary>
    /// <param name="weighted">The weighted successor value to project.</param>
    public WeightedSuccessorsAsSuccessors(TWeighted weighted) => _weighted = weighted;

    /// <inheritdoc/>
    public EdgeTargets<TVertex, TEdgeData, TEdges> Successors(TVertex vertex) => new(_weighted.Successors(vertex));
}
