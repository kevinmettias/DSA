using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class RetrogradeAnalysisDimensions() : FamilyDimensions(typeof(RetrogradeAnalysisConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("RetrogradeSolve",
            Rung.Closed,
            "Backward induction over an acyclic take-away game whose predecessors are laid out directly or read through a view.",
            Bound(StrategyDimension.Identity, "pile size numbers each position", "pile position indices"),
            Bound(StrategyDimension.Topology, "an acyclic take-away game graph", "acyclic take-away game graph"),
            Open(StrategyDimension.Storage, "the predecessors are store layouts or a view", "hand-laid predecessor arrays", "reversed successors view"),
            NotApplicable(StrategyDimension.Balance, "the game graph is given and never balanced"),
            Open(StrategyDimension.Access, "predecessors are read from arrays or per position", "parallel predecessor range", "predecessor view per position"),
            Bound(StrategyDimension.Algebra, "normal-play backward induction", "normal-play backward induction"),
            Bound(StrategyDimension.Workspace, "outcome and predecessor counts", "outcome and predecessor counts"),
            Bound(StrategyDimension.Execution, "retrograde propagation", "retrograde propagation")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("HandLaidPredecessors", "RetrogradeSolve",
            Select(StrategyDimension.Identity, "pile position indices"),
            Select(StrategyDimension.Topology, "acyclic take-away game graph"),
            Select(StrategyDimension.Storage, "hand-laid predecessor arrays"),
            Select(StrategyDimension.Access, "parallel predecessor range"),
            Select(StrategyDimension.Algebra, "normal-play backward induction"),
            Select(StrategyDimension.Workspace, "outcome and predecessor counts"),
            Select(StrategyDimension.Execution, "retrograde propagation")),
        Configure("ReversedSuccessors", "RetrogradeSolve",
            Select(StrategyDimension.Identity, "pile position indices"),
            Select(StrategyDimension.Topology, "acyclic take-away game graph"),
            Select(StrategyDimension.Storage, "reversed successors view"),
            Select(StrategyDimension.Access, "predecessor view per position"),
            Select(StrategyDimension.Algebra, "normal-play backward induction"),
            Select(StrategyDimension.Workspace, "outcome and predecessor counts"),
            Select(StrategyDimension.Execution, "retrograde propagation")),
    ];
}
