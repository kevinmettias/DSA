using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Traversal;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ReduceOrderDimensions() : FamilyDimensions(typeof(ReduceOrderConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("ReduceOrder",
            Rung.StaticallyComposed,
            "Runs one reduce algebra over a graph under a traversal frontier order.",
            Bound(StrategyDimension.Topology, "the reduce accepts any graph topology", "general graph"),
            NotApplicable(StrategyDimension.Balance, "a traversal frontier has no balancing policy"),
            Open(StrategyDimension.Access, "the frontier decides which discovered node is read next", "queue frontier", "stack frontier"),
            Bound(StrategyDimension.Algebra, "the configured reduce algebra threads state through the walk", "configured reduce algebra"),
            Open(StrategyDimension.Workspace, "the frontier is a queue or a stack", "queue", "stack"),
            Open(StrategyDimension.Execution, "nodes are expanded breadth-first or depth-first", "breadth-first reduce order", "depth-first reduce order")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("BreadthFirst", "ReduceOrder",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "queue frontier"),
            Select(StrategyDimension.Algebra, "configured reduce algebra"),
            Select(StrategyDimension.Workspace, "queue"),
            Select(StrategyDimension.Execution, "breadth-first reduce order")),
        Configure("DepthFirst", "ReduceOrder",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "stack frontier"),
            Select(StrategyDimension.Algebra, "configured reduce algebra"),
            Select(StrategyDimension.Workspace, "stack"),
            Select(StrategyDimension.Execution, "depth-first reduce order")),
    ];
}
