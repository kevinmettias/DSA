using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Traversal;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ConnectedComponentsOrderDimensions() : FamilyDimensions(typeof(ConnectedComponentsOrderConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("ReduceOrderTraversal",
            Rung.Closed,
            "A component count over a grid graph through a depth-first or breadth-first reduce order.",
            Bound(StrategyDimension.Identity, "grid cells", "grid cells"),
            Bound(StrategyDimension.Topology, "a grid graph", "grid graph"),
            Bound(StrategyDimension.Storage, "the grid and visited markers", "grid and visited markers"),
            NotApplicable(StrategyDimension.Balance, "a grid graph has no tree shape to balance"),
            Bound(StrategyDimension.Access, "grid neighbor enumeration", "grid neighbor enumeration"),
            Bound(StrategyDimension.Algebra, "component count reduction", "component count reduction"),
            Bound(StrategyDimension.Workspace, "visited markers and a frontier", "visited markers and a frontier"),
            Open(StrategyDimension.Execution, "the reduce order of the traversal", "depth-first reduce order", "breadth-first reduce order")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("DepthFirst", "ReduceOrderTraversal",
            Select(StrategyDimension.Identity, "grid cells"),
            Select(StrategyDimension.Topology, "grid graph"),
            Select(StrategyDimension.Storage, "grid and visited markers"),
            Select(StrategyDimension.Access, "grid neighbor enumeration"),
            Select(StrategyDimension.Algebra, "component count reduction"),
            Select(StrategyDimension.Workspace, "visited markers and a frontier"),
            Select(StrategyDimension.Execution, "depth-first reduce order")),
        Configure("BreadthFirst", "ReduceOrderTraversal",
            Select(StrategyDimension.Identity, "grid cells"),
            Select(StrategyDimension.Topology, "grid graph"),
            Select(StrategyDimension.Storage, "grid and visited markers"),
            Select(StrategyDimension.Access, "grid neighbor enumeration"),
            Select(StrategyDimension.Algebra, "component count reduction"),
            Select(StrategyDimension.Workspace, "visited markers and a frontier"),
            Select(StrategyDimension.Execution, "breadth-first reduce order")),
    ];
}
