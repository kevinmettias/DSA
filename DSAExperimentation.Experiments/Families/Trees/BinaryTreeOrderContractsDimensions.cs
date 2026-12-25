using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Trees;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class BinaryTreeOrderContractsDimensions() : FamilyDimensions(typeof(BinaryTreeOrderContractsConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("DedicatedTreeSlots",
            Rung.FullySpecialized,
            "The dedicated linked-node binary tree's slot source.",
            Bound(StrategyDimension.Identity, "the tree's nodes are dense integer indices", "dense node indices"),
            Bound(StrategyDimension.Topology, "the slots source reads a binary tree", "tree"),
            Bound(StrategyDimension.Arity, "each node has two child slots", "two child slots"),
            Bound(StrategyDimension.ChildOrder, "the slots are named left and right", "left then right"),
            Bound(StrategyDimension.Storage, "the tree is one linked node per vertex", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the search tree is built and given; no balancing policy is part of the contract"),
            Bound(StrategyDimension.Access, "a node's slots are read through the slots source", "slots source lookup"),
            Bound(StrategyDimension.Execution, "slot lookup is direct on the node", "slot source lookup")),
        Template("FormSlots",
            Rung.Closed,
            "The arena form's slots source over validated parallel arrays.",
            Bound(StrategyDimension.Identity, "the form's nodes are dense integer indices", "dense form indices"),
            Bound(StrategyDimension.Topology, "the form validated a binary tree", "tree"),
            Bound(StrategyDimension.Arity, "each form node has two child slots", "two child slots"),
            Bound(StrategyDimension.ChildOrder, "the slots are named left and right", "left then right"),
            Bound(StrategyDimension.Storage, "the form's parallel arrays hold values and slots", "form arrays"),
            NotApplicable(StrategyDimension.Balance, "the search tree is built and given; no balancing policy is part of the contract"),
            Bound(StrategyDimension.Access, "a node's slots are read through the slots source", "slots source lookup"),
            Bound(StrategyDimension.Execution, "slot lookup reads the validated form arrays", "slot source lookup")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("OverDedicatedTree", "DedicatedTreeSlots",
            Select(StrategyDimension.Identity, "dense node indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "slots source lookup"),
            Select(StrategyDimension.Execution, "slot source lookup")),
        Configure("OverForm", "FormSlots",
            Select(StrategyDimension.Identity, "dense form indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "form arrays"),
            Select(StrategyDimension.Access, "slots source lookup"),
            Select(StrategyDimension.Execution, "slot source lookup")),
    ];
}
