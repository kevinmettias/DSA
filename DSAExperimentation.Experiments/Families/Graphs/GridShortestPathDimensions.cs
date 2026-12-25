using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class GridShortestPathDimensions() : FamilyDimensions(typeof(GridShortestPathConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("GridShortestPath",
            Rung.Closed,
            "Breadth-first distance walk over a grid whose vertices are reference nodes or values.",
            Open(StrategyDimension.Identity, "grid vertices are reference nodes or value positions", "reference nodes", "value positions"),
            Bound(StrategyDimension.Topology, "the graph is a unit-step grid", "grid graph"),
            Bound(StrategyDimension.Storage, "the grid and distance map hold the search", "grid and distance map"),
            NotApplicable(StrategyDimension.Balance, "a grid frontier has no tree shape to balance"),
            Bound(StrategyDimension.Access, "neighbors are enumerated by grid steps", "neighbor enumeration"),
            Bound(StrategyDimension.Algebra, "each step has unit cost", "unit edge costs"),
            Bound(StrategyDimension.Workspace, "the distance map is the workspace", "distance map"),
            Bound(StrategyDimension.Execution, "breadth-first walk over grid neighbors", "breadth-first distance walk")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ReferenceNode", "GridShortestPath",
            Select(StrategyDimension.Identity, "reference nodes"),
            Select(StrategyDimension.Topology, "grid graph"),
            Select(StrategyDimension.Storage, "grid and distance map"),
            Select(StrategyDimension.Access, "neighbor enumeration"),
            Select(StrategyDimension.Algebra, "unit edge costs"),
            Select(StrategyDimension.Workspace, "distance map"),
            Select(StrategyDimension.Execution, "breadth-first distance walk")),
        Configure("ValueVertex", "GridShortestPath",
            Select(StrategyDimension.Identity, "value positions"),
            Select(StrategyDimension.Topology, "grid graph"),
            Select(StrategyDimension.Storage, "grid and distance map"),
            Select(StrategyDimension.Access, "neighbor enumeration"),
            Select(StrategyDimension.Algebra, "unit edge costs"),
            Select(StrategyDimension.Workspace, "distance map"),
            Select(StrategyDimension.Execution, "breadth-first distance walk")),
    ];
}
