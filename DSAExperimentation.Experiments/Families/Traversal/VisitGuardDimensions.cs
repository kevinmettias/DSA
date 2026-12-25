using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Traversal;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class VisitGuardDimensions() : FamilyDimensions(typeof(VisitGuardConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("UnguardedWalk",
            Rung.FullySpecialized,
            "Walks a tree with no visited guard, relying on unique ancestry.",
            Bound(StrategyDimension.Topology, "the topology promise is a tree with unique ancestry", "tree"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology", "children view"),
            Bound(StrategyDimension.Algebra, "the walk computes its configured reduction", "configured walk algebra"),
            Eliminated(StrategyDimension.Workspace, "no visited guard is kept"),
            Bound(StrategyDimension.Execution, "recursive walk", "recursive walk")),
        Template("TrackedWalk",
            Rung.Closed,
            "Walks any graph carrying a visited guard.",
            Bound(StrategyDimension.Topology, "the topology may be any graph", "general graph"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology", "children view"),
            Bound(StrategyDimension.Algebra, "the walk computes its configured reduction", "configured walk algebra"),
            Bound(StrategyDimension.Workspace, "a visited guard tracks expanded vertices", "visited guard set"),
            Bound(StrategyDimension.Execution, "guarded walk", "guarded walk")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Unguarded", "UnguardedWalk",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured walk algebra"),
            Select(StrategyDimension.Execution, "recursive walk")),
        Configure("Tracked", "TrackedWalk",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured walk algebra"),
            Select(StrategyDimension.Workspace, "visited guard set"),
            Select(StrategyDimension.Execution, "guarded walk")),
    ];
}
