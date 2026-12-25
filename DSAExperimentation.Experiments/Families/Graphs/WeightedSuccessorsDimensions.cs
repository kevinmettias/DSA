using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class WeightedSuccessorsDimensions() : FamilyDimensions(typeof(WeightedSuccessorsConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("WeightedAdjacencyArray",
            Rung.Closed,
            "One list of weighted out-edges per vertex.",
            Bound(StrategyDimension.Identity, "vertices are dense integer indices", "integer vertices"),
            Bound(StrategyDimension.Topology, "the relation is a weighted graph", "weighted graph"),
            Bound(StrategyDimension.Storage, "one growable list of weighted out-edges per vertex", "one list of weighted out-edges per vertex"),
            NotApplicable(StrategyDimension.Balance, "graph adjacency has no shape to balance"),
            Bound(StrategyDimension.Access, "a vertex's weighted successors are enumerated", "successor enumeration"),
            Bound(StrategyDimension.Algebra, "edge weights are summed along a route", "weighted edge addition"),
            Bound(StrategyDimension.Workspace, "the per-vertex lists are the storage", "per-vertex lists"),
            Bound(StrategyDimension.Execution, "enumerate each vertex's out-edge list", "list enumeration per vertex")),
        Template("CompressedWeightedSuccessors",
            Rung.Closed,
            "Edges compressed into flat runs grouped by source vertex.",
            Bound(StrategyDimension.Identity, "vertices are dense integer indices", "integer vertices"),
            Bound(StrategyDimension.Topology, "the relation is a weighted graph", "weighted graph"),
            Bound(StrategyDimension.Storage, "compressed runs of weighted edges hold the graph", "compressed runs of weighted edges"),
            NotApplicable(StrategyDimension.Balance, "graph adjacency has no shape to balance"),
            Bound(StrategyDimension.Access, "a vertex's weighted successors are enumerated", "successor enumeration"),
            Bound(StrategyDimension.Algebra, "edge weights are summed along a route", "weighted edge addition"),
            Bound(StrategyDimension.Workspace, "the compressed edge runs are the storage", "compressed edge runs"),
            Bound(StrategyDimension.Execution, "scan the vertex's run of compressed edges", "range scan of compressed runs")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("AdjacencyArray", "WeightedAdjacencyArray",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Storage, "one list of weighted out-edges per vertex"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Algebra, "weighted edge addition"),
            Select(StrategyDimension.Workspace, "per-vertex lists"),
            Select(StrategyDimension.Execution, "list enumeration per vertex")),
        Configure("Compressed", "CompressedWeightedSuccessors",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Storage, "compressed runs of weighted edges"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Algebra, "weighted edge addition"),
            Select(StrategyDimension.Workspace, "compressed edge runs"),
            Select(StrategyDimension.Execution, "range scan of compressed runs")),
    ];
}
