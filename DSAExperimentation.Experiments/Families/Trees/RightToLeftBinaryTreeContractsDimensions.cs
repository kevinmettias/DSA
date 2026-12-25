using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Trees;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class RightToLeftBinaryTreeContractsDimensions() : FamilyDimensions(typeof(RightToLeftBinaryTreeContractsConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("RightToLeftBinaryTreeContract",
            Rung.Closed,
            "A binary tree viewed right to left through one child-slot storage source.",
            Bound(StrategyDimension.Identity, "integer vertex labels", "integer vertex labels"),
            Bound(StrategyDimension.Topology, "a tree", "tree"),
            Bound(StrategyDimension.Arity, "two child slots", "two child slots"),
            Bound(StrategyDimension.ChildOrder, "right then left", "right then left"),
            Open(StrategyDimension.Storage, "the tree source", "positional graph", "positional DAG", "bounded tree positions", "form slot arrays", "linked nodes", "dedicated left-right arrays"),
            NotApplicable(StrategyDimension.Balance, "the given tree is never rebalanced"),
            Bound(StrategyDimension.Access, "reversed children over slots", "reversed children over slots"),
            NotApplicable(StrategyDimension.Algebra, "the contract reads a tree and combines no elements"),
            Bound(StrategyDimension.Workspace, "the child slots source", "child slots source"),
            Bound(StrategyDimension.Execution, "right-to-left slot navigation", "right-to-left slot navigation")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("PositionalGraphConfigured", "RightToLeftBinaryTreeContract",
            Select(StrategyDimension.Identity, "integer vertex labels"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "right then left"),
            Select(StrategyDimension.Storage, "positional graph"),
            Select(StrategyDimension.Access, "reversed children over slots"),
            Select(StrategyDimension.Workspace, "child slots source"),
            Select(StrategyDimension.Execution, "right-to-left slot navigation")),
        Configure("PositionalDagConfigured", "RightToLeftBinaryTreeContract",
            Select(StrategyDimension.Identity, "integer vertex labels"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "right then left"),
            Select(StrategyDimension.Storage, "positional DAG"),
            Select(StrategyDimension.Access, "reversed children over slots"),
            Select(StrategyDimension.Workspace, "child slots source"),
            Select(StrategyDimension.Execution, "right-to-left slot navigation")),
        Configure("BoundedTreeConfigured", "RightToLeftBinaryTreeContract",
            Select(StrategyDimension.Identity, "integer vertex labels"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "right then left"),
            Select(StrategyDimension.Storage, "bounded tree positions"),
            Select(StrategyDimension.Access, "reversed children over slots"),
            Select(StrategyDimension.Workspace, "child slots source"),
            Select(StrategyDimension.Execution, "right-to-left slot navigation")),
        Configure("SlotTreeOverForm", "RightToLeftBinaryTreeContract",
            Select(StrategyDimension.Identity, "integer vertex labels"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "right then left"),
            Select(StrategyDimension.Storage, "form slot arrays"),
            Select(StrategyDimension.Access, "reversed children over slots"),
            Select(StrategyDimension.Workspace, "child slots source"),
            Select(StrategyDimension.Execution, "right-to-left slot navigation")),
        Configure("SlotTreeOverLinkedNodes", "RightToLeftBinaryTreeContract",
            Select(StrategyDimension.Identity, "integer vertex labels"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "right then left"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "reversed children over slots"),
            Select(StrategyDimension.Workspace, "child slots source"),
            Select(StrategyDimension.Execution, "right-to-left slot navigation")),
        Configure("Dedicated", "RightToLeftBinaryTreeContract",
            Select(StrategyDimension.Identity, "integer vertex labels"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "right then left"),
            Select(StrategyDimension.Storage, "dedicated left-right arrays"),
            Select(StrategyDimension.Access, "reversed children over slots"),
            Select(StrategyDimension.Workspace, "child slots source"),
            Select(StrategyDimension.Execution, "right-to-left slot navigation")),
    ];
}
