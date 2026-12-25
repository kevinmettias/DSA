using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class UnweightedRepresentationDimensions() : FamilyDimensions(typeof(UnweightedRepresentationConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("UnweightedGraph",
            Rung.Closed,
            "An unweighted directed graph reached through one of several edge storage layouts.",
            Bound(StrategyDimension.Identity, "integer vertices", "integer vertices"),
            Bound(StrategyDimension.Topology, "a directed unweighted graph", "directed unweighted graph"),
            Open(StrategyDimension.Storage, "the edge storage layout", "adjacency nodes", "one array of targets per vertex", "compressed target runs", "sorted edge list", "bit matrix"),
            NotApplicable(StrategyDimension.Balance, "a graph has no tree shape to balance"),
            Open(StrategyDimension.Access, "outgoing targets are reached through the layout", "node neighbor iteration", "array neighbor iteration", "compressed range iteration", "sorted edge range iteration", "bit-row iteration"),
            Bound(StrategyDimension.Workspace, "the representation storage only", "representation storage only"),
            Bound(StrategyDimension.Execution, "edge enumeration", "edge enumeration")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Nodes", "UnweightedGraph",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "directed unweighted graph"),
            Select(StrategyDimension.Storage, "adjacency nodes"),
            Select(StrategyDimension.Access, "node neighbor iteration"),
            Select(StrategyDimension.Workspace, "representation storage only"),
            Select(StrategyDimension.Execution, "edge enumeration")),
        Configure("ArraysPerVertex", "UnweightedGraph",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "directed unweighted graph"),
            Select(StrategyDimension.Storage, "one array of targets per vertex"),
            Select(StrategyDimension.Access, "array neighbor iteration"),
            Select(StrategyDimension.Workspace, "representation storage only"),
            Select(StrategyDimension.Execution, "edge enumeration")),
        Configure("Compressed", "UnweightedGraph",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "directed unweighted graph"),
            Select(StrategyDimension.Storage, "compressed target runs"),
            Select(StrategyDimension.Access, "compressed range iteration"),
            Select(StrategyDimension.Workspace, "representation storage only"),
            Select(StrategyDimension.Execution, "edge enumeration")),
        Configure("SortedEdges", "UnweightedGraph",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "directed unweighted graph"),
            Select(StrategyDimension.Storage, "sorted edge list"),
            Select(StrategyDimension.Access, "sorted edge range iteration"),
            Select(StrategyDimension.Workspace, "representation storage only"),
            Select(StrategyDimension.Execution, "edge enumeration")),
        Configure("BitMatrix", "UnweightedGraph",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "directed unweighted graph"),
            Select(StrategyDimension.Storage, "bit matrix"),
            Select(StrategyDimension.Access, "bit-row iteration"),
            Select(StrategyDimension.Workspace, "representation storage only"),
            Select(StrategyDimension.Execution, "edge enumeration")),
    ];
}
