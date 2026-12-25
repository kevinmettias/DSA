using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Folding;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class FoldTierDimensions() : FamilyDimensions(typeof(FoldTierConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("TreeFoldTier",
            Rung.FullySpecialized,
            "Tree-tier fold trusts unique ancestry and keeps no memo or guard.",
            Bound(StrategyDimension.Topology, "the topology promise is a tree with unique ancestry", "tree"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology's children view", "children view"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra"),
            Eliminated(StrategyDimension.Workspace, "no memo of completed results and no in-progress guard"),
            Bound(StrategyDimension.Execution, "recursive fold over the given topology", "recursive fold")),
        Template("DagFoldTier",
            Rung.Closed,
            "DAG-tier fold keeps a memo of completed results and drops cycle detection.",
            Bound(StrategyDimension.Topology, "the topology promise is acyclic", "acyclic"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology's children view", "children view"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra"),
            Bound(StrategyDimension.Workspace, "a memo holds each completed result once", "memo of completed results"),
            Bound(StrategyDimension.Execution, "recursive memoized fold", "recursive memoized fold")),
        Template("GraphFoldTier",
            Rung.Closed,
            "Graph-tier fold keeps both a result memo and an in-progress guard against cycles.",
            Bound(StrategyDimension.Topology, "the topology may be any graph and may hold cycles", "general graph"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology's children view", "children view"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra"),
            Bound(StrategyDimension.Workspace, "a memo holds results and an in-progress set guards cycles", "memo and in-progress cycle guard"),
            Bound(StrategyDimension.Execution, "checked recursive fold", "checked recursive fold")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("TreeTier", "TreeFoldTier",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured fold algebra"),
            Select(StrategyDimension.Execution, "recursive fold")),
        Configure("DagTier", "DagFoldTier",
            Select(StrategyDimension.Topology, "acyclic"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured fold algebra"),
            Select(StrategyDimension.Workspace, "memo of completed results"),
            Select(StrategyDimension.Execution, "recursive memoized fold")),
        Configure("GraphTier", "GraphFoldTier",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured fold algebra"),
            Select(StrategyDimension.Workspace, "memo and in-progress cycle guard"),
            Select(StrategyDimension.Execution, "checked recursive fold")),
    ];
}
