using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Frontiers;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ParetoFrontierDimensions() : FamilyDimensions(typeof(ParetoFrontierConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("ParetoFrontier",
            Rung.Closed,
            "A two-objective Pareto frontier held as a scanned list or an X-sorted staircase.",
            Bound(StrategyDimension.Identity, "two-objective points", "two-objective points"),
            Bound(StrategyDimension.Topology, "the minimize-both partial order", "minimize-both partial order"),
            Open(StrategyDimension.Storage, "the frontier storage", "scanned list", "staircase sorted by X"),
            NotApplicable(StrategyDimension.Balance, "a frontier has no tree shape to balance"),
            Open(StrategyDimension.Access, "the frontier is scanned or searched by X", "linear scan", "binary search by X"),
            Bound(StrategyDimension.Algebra, "dominance order", "dominance order"),
            Bound(StrategyDimension.Workspace, "frontier points", "frontier points"),
            Bound(StrategyDimension.Execution, "insertion and dominance pruning", "insertion and dominance pruning")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ScannedList", "ParetoFrontier",
            Select(StrategyDimension.Identity, "two-objective points"),
            Select(StrategyDimension.Topology, "minimize-both partial order"),
            Select(StrategyDimension.Storage, "scanned list"),
            Select(StrategyDimension.Access, "linear scan"),
            Select(StrategyDimension.Algebra, "dominance order"),
            Select(StrategyDimension.Workspace, "frontier points"),
            Select(StrategyDimension.Execution, "insertion and dominance pruning")),
        Configure("Staircase", "ParetoFrontier",
            Select(StrategyDimension.Identity, "two-objective points"),
            Select(StrategyDimension.Topology, "minimize-both partial order"),
            Select(StrategyDimension.Storage, "staircase sorted by X"),
            Select(StrategyDimension.Access, "binary search by X"),
            Select(StrategyDimension.Algebra, "dominance order"),
            Select(StrategyDimension.Workspace, "frontier points"),
            Select(StrategyDimension.Execution, "insertion and dominance pruning")),
    ];
}
