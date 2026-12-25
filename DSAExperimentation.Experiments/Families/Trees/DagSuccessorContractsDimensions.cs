using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Trees;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class DagSuccessorContractsDimensions() : FamilyDimensions(typeof(DagSuccessorContractsConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("SharedDiamondDag",
            Rung.Closed,
            "A hand-built DAG whose diamond shares a descendant.",
            Bound(StrategyDimension.Identity, "vertices are integer indices", "integer vertices"),
            Bound(StrategyDimension.Topology, "the successors form a DAG with a shared descendant", "acyclic graph"),
            Bound(StrategyDimension.Storage, "the successors are a hand-built adjacency list", "hand-built successors with shared descendant"),
            NotApplicable(StrategyDimension.Balance, "a DAG has no tree shape to balance"),
            Bound(StrategyDimension.Access, "a vertex's successors are enumerated", "successor enumeration"),
            Bound(StrategyDimension.Execution, "successor lookup reads the hand-built graph", "successor lookup")),
        Template("DagSuccessorView",
            Rung.Closed,
            "A DAG successor view over a diamond, a validated form or an edited graph.",
            Bound(StrategyDimension.Identity, "vertices are integer indices", "integer vertices"),
            Bound(StrategyDimension.Topology, "the successors form an acyclic graph", "acyclic graph"),
            Open(StrategyDimension.Storage, "the DAG is viewed from a diamond fixture, a validated form or an edited graph", "diamond successor view", "form dag successor view", "rows of an edited graph", "parents in an edited graph"),
            NotApplicable(StrategyDimension.Balance, "a DAG has no tree shape to balance"),
            Bound(StrategyDimension.Access, "a vertex's successors are enumerated", "successor enumeration"),
            Bound(StrategyDimension.Execution, "successor lookup reads the view", "successor lookup")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("SharedDiamondDag", "SharedDiamondDag",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "acyclic graph"),
            Select(StrategyDimension.Storage, "hand-built successors with shared descendant"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Execution, "successor lookup")),
        Configure("DiamondAsDag", "DagSuccessorView",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "acyclic graph"),
            Select(StrategyDimension.Storage, "diamond successor view"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Execution, "successor lookup")),
        Configure("EditedDag", "DagSuccessorView",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "acyclic graph"),
            Select(StrategyDimension.Storage, "rows of an edited graph"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Execution, "successor lookup")),
        Configure("EditedDagTurnedRound", "DagSuccessorView",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "acyclic graph"),
            Select(StrategyDimension.Storage, "parents in an edited graph"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Execution, "successor lookup")),
        Configure("FormAsDag", "DagSuccessorView",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "acyclic graph"),
            Select(StrategyDimension.Storage, "form dag successor view"),
            Select(StrategyDimension.Access, "successor enumeration"),
            Select(StrategyDimension.Execution, "successor lookup")),
    ];
}
