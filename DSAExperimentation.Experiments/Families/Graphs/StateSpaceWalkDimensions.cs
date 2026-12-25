using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class StateSpaceWalkDimensions() : FamilyDimensions(typeof(StateSpaceWalkConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("Map",
            Rung.Closed,
            "Whole-map breadth-first search over a lock state graph identified by reference nodes or value vertices.",
            Open(StrategyDimension.Identity, "states are reference nodes or value vertices", "reference state nodes", "value vertices"),
            Bound(StrategyDimension.Topology, "a lock state graph", "lock state graph"),
            Bound(StrategyDimension.Storage, "a successor view over lock turns", "successor view over lock turns"),
            NotApplicable(StrategyDimension.Balance, "a state graph has no tree shape to balance"),
            Bound(StrategyDimension.Access, "neighbors are lock turns", "lock-turn neighbors"),
            Bound(StrategyDimension.Algebra, "every turn has unit cost", "unit-cost turns"),
            Bound(StrategyDimension.Workspace, "a whole distance map", "distance map"),
            Bound(StrategyDimension.Execution, "whole-map breadth-first", "whole-map breadth-first")),
        Template("Search",
            Rung.Closed,
            "Early-stopping breadth-first search over a lock state graph identified by reference nodes or value vertices.",
            Open(StrategyDimension.Identity, "states are reference nodes or value vertices", "reference state nodes", "value vertices"),
            Bound(StrategyDimension.Topology, "a lock state graph", "lock state graph"),
            Bound(StrategyDimension.Storage, "a successor view over lock turns", "successor view over lock turns"),
            NotApplicable(StrategyDimension.Balance, "a state graph has no tree shape to balance"),
            Bound(StrategyDimension.Access, "neighbors are lock turns", "lock-turn neighbors"),
            Bound(StrategyDimension.Algebra, "every turn has unit cost", "unit-cost turns"),
            Bound(StrategyDimension.Workspace, "a frontier and distance map", "frontier and distance map"),
            Bound(StrategyDimension.Execution, "early-stopping breadth-first", "early-stopping breadth-first")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ReferenceMap", "Map",
            Select(StrategyDimension.Identity, "reference state nodes"),
            Select(StrategyDimension.Topology, "lock state graph"),
            Select(StrategyDimension.Storage, "successor view over lock turns"),
            Select(StrategyDimension.Access, "lock-turn neighbors"),
            Select(StrategyDimension.Algebra, "unit-cost turns"),
            Select(StrategyDimension.Workspace, "distance map"),
            Select(StrategyDimension.Execution, "whole-map breadth-first")),
        Configure("ValueMap", "Map",
            Select(StrategyDimension.Identity, "value vertices"),
            Select(StrategyDimension.Topology, "lock state graph"),
            Select(StrategyDimension.Storage, "successor view over lock turns"),
            Select(StrategyDimension.Access, "lock-turn neighbors"),
            Select(StrategyDimension.Algebra, "unit-cost turns"),
            Select(StrategyDimension.Workspace, "distance map"),
            Select(StrategyDimension.Execution, "whole-map breadth-first")),
        Configure("ReferenceSearch", "Search",
            Select(StrategyDimension.Identity, "reference state nodes"),
            Select(StrategyDimension.Topology, "lock state graph"),
            Select(StrategyDimension.Storage, "successor view over lock turns"),
            Select(StrategyDimension.Access, "lock-turn neighbors"),
            Select(StrategyDimension.Algebra, "unit-cost turns"),
            Select(StrategyDimension.Workspace, "frontier and distance map"),
            Select(StrategyDimension.Execution, "early-stopping breadth-first")),
        Configure("ValueSearch", "Search",
            Select(StrategyDimension.Identity, "value vertices"),
            Select(StrategyDimension.Topology, "lock state graph"),
            Select(StrategyDimension.Storage, "successor view over lock turns"),
            Select(StrategyDimension.Access, "lock-turn neighbors"),
            Select(StrategyDimension.Algebra, "unit-cost turns"),
            Select(StrategyDimension.Workspace, "frontier and distance map"),
            Select(StrategyDimension.Execution, "early-stopping breadth-first")),
    ];
}
