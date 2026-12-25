using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Folding;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class TreeFoldEvaluationDimensions() : FamilyDimensions(typeof(TreeFoldEvaluationConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("TreeFoldEvaluation",
            Rung.StaticallyComposed,
            "Evaluates a tree fold recursively or with an explicit frame stack, holding the tree and algebra fixed.",
            Bound(StrategyDimension.Topology, "the evaluation assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "the linked node exposes two named child slots", "two child slots"),
            Bound(StrategyDimension.Storage, "the tree is linked nodes", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the evaluation never restructures the given tree"),
            Open(StrategyDimension.Workspace, "the evaluation keeps its pending work on the call stack or an explicit frame stack", "call stack", "explicit frame stack"),
            Open(StrategyDimension.Execution, "evaluation is recursive or iterative", "recursive fold", "iterative fold"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Recursive", "TreeFoldEvaluation",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Workspace, "call stack"),
            Select(StrategyDimension.Execution, "recursive fold"),
            Select(StrategyDimension.Algebra, "configured fold algebra")),
        Configure("Iterative", "TreeFoldEvaluation",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Workspace, "explicit frame stack"),
            Select(StrategyDimension.Execution, "iterative fold"),
            Select(StrategyDimension.Algebra, "configured fold algebra")),
    ];
}
