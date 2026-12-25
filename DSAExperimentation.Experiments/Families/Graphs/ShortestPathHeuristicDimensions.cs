using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ShortestPathHeuristicDimensions() : FamilyDimensions(typeof(ShortestPathHeuristicConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("ShortestPath",
            Rung.StaticallyComposed,
            "Dijkstra and A* are one priority-frontier relaxation engine with the heuristic injected.",
            Bound(StrategyDimension.Identity, "vertices are grid cells", "grid cell vertices"),
            Bound(StrategyDimension.Topology, "the graph is a weighted grid", "weighted grid graph"),
            Bound(StrategyDimension.Storage, "distances, settled states and a priority frontier hold the search", "distance map and priority frontier"),
            NotApplicable(StrategyDimension.Balance, "a priority frontier has no tree shape to balance"),
            Bound(StrategyDimension.Access, "the frontier pops the least key and relaxes outgoing edges", "frontier pop and edge relaxation"),
            Open(StrategyDimension.Algebra, "the heuristic is zero for Dijkstra or Manhattan for A*", "zero heuristic", "Manhattan heuristic"),
            Bound(StrategyDimension.Workspace, "the distance map, settled set and frontier are the workspace", "distance map and settled set"),
            Bound(StrategyDimension.Execution, "relax with a priority frontier and skip stale entries", "priority frontier relaxation")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Dijkstra", "ShortestPath",
            Select(StrategyDimension.Identity, "grid cell vertices"),
            Select(StrategyDimension.Topology, "weighted grid graph"),
            Select(StrategyDimension.Storage, "distance map and priority frontier"),
            Select(StrategyDimension.Access, "frontier pop and edge relaxation"),
            Select(StrategyDimension.Algebra, "zero heuristic"),
            Select(StrategyDimension.Workspace, "distance map and settled set"),
            Select(StrategyDimension.Execution, "priority frontier relaxation")),
        Configure("AStar", "ShortestPath",
            Select(StrategyDimension.Identity, "grid cell vertices"),
            Select(StrategyDimension.Topology, "weighted grid graph"),
            Select(StrategyDimension.Storage, "distance map and priority frontier"),
            Select(StrategyDimension.Access, "frontier pop and edge relaxation"),
            Select(StrategyDimension.Algebra, "Manhattan heuristic"),
            Select(StrategyDimension.Workspace, "distance map and settled set"),
            Select(StrategyDimension.Execution, "priority frontier relaxation")),
    ];
}
