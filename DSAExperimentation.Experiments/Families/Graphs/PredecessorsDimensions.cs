using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class PredecessorsDimensions() : FamilyDimensions(typeof(PredecessorsConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("PredecessorRelation",
            Rung.Closed,
            "Predecessors of a directed graph held as derived lists, compressed runs, forward successors or an edge scan.",
            Open(StrategyDimension.Identity, "vertices are dense range indices or plain integer vertices", "dense range vertices", "plain integer vertices"),
            Bound(StrategyDimension.Topology, "a directed graph", "directed graph"),
            Open(StrategyDimension.Storage, "the reverse relation storage", "reversed adjacency lists", "compressed predecessor runs", "forward successors as reverse", "scanned forward successors"),
            NotApplicable(StrategyDimension.Balance, "a directed graph has no tree shape to balance"),
            Open(StrategyDimension.Access, "predecessors are iterated or scanned on demand", "predecessor iteration", "edge scan per question"),
            Bound(StrategyDimension.Algebra, "relation reversal", "relation reversal"),
            Open(StrategyDimension.Workspace, "the derived workspace", "per-vertex predecessor lists", "compressed predecessor runs", "no derived workspace", "none; scans forward successors"),
            Open(StrategyDimension.Execution, "when the reverse relation is built", "build lists on construction", "build compressed runs on construction", "read forward successors", "scan every edge per question")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Reversed", "PredecessorRelation",
            Select(StrategyDimension.Identity, "dense range vertices"),
            Select(StrategyDimension.Topology, "directed graph"),
            Select(StrategyDimension.Storage, "reversed adjacency lists"),
            Select(StrategyDimension.Access, "predecessor iteration"),
            Select(StrategyDimension.Algebra, "relation reversal"),
            Select(StrategyDimension.Workspace, "per-vertex predecessor lists"),
            Select(StrategyDimension.Execution, "build lists on construction")),
        Configure("Compressed", "PredecessorRelation",
            Select(StrategyDimension.Identity, "plain integer vertices"),
            Select(StrategyDimension.Topology, "directed graph"),
            Select(StrategyDimension.Storage, "compressed predecessor runs"),
            Select(StrategyDimension.Access, "predecessor iteration"),
            Select(StrategyDimension.Algebra, "relation reversal"),
            Select(StrategyDimension.Workspace, "compressed predecessor runs"),
            Select(StrategyDimension.Execution, "build compressed runs on construction")),
        Configure("Symmetric", "PredecessorRelation",
            Select(StrategyDimension.Identity, "plain integer vertices"),
            Select(StrategyDimension.Topology, "directed graph"),
            Select(StrategyDimension.Storage, "forward successors as reverse"),
            Select(StrategyDimension.Access, "predecessor iteration"),
            Select(StrategyDimension.Algebra, "relation reversal"),
            Select(StrategyDimension.Workspace, "no derived workspace"),
            Select(StrategyDimension.Execution, "read forward successors")),
        Configure("Scanned", "PredecessorRelation",
            Select(StrategyDimension.Identity, "plain integer vertices"),
            Select(StrategyDimension.Topology, "directed graph"),
            Select(StrategyDimension.Storage, "scanned forward successors"),
            Select(StrategyDimension.Access, "edge scan per question"),
            Select(StrategyDimension.Algebra, "relation reversal"),
            Select(StrategyDimension.Workspace, "none; scans forward successors"),
            Select(StrategyDimension.Execution, "scan every edge per question")),
    ];
}
