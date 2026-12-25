using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class LabeledTransitionTreeDimensions() : FamilyDimensions(typeof(LabeledTransitionTreeConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("GeneralTransitionTree",
            Rung.Closed,
            "A labeled transition tree over dense state indices whose states map labels to targets.",
            Bound(StrategyDimension.Identity, "states are dense state indices", "dense state indices"),
            Bound(StrategyDimension.Topology, "a labeled transition tree rooted at zero", "labeled transition tree"),
            Bound(StrategyDimension.Storage, "each state maps its labels to target indices", "transition maps per state"),
            NotApplicable(StrategyDimension.Balance, "a labeled transition tree has no tree shape to balance"),
            Bound(StrategyDimension.Access, "a labeled transition lookup follows one label at a time", "labeled transition lookup"),
            Bound(StrategyDimension.Workspace, "the state transition maps hold the tree", "state transition maps"),
            Bound(StrategyDimension.Execution, "walk the probe's labels from the root", "root-to-probe walk")),
        Template("PrefixTrie",
            Rung.Closed,
            "A dense-slot word trie read as a labeled transition tree through its child store.",
            Bound(StrategyDimension.Identity, "states are trie node references", "trie node references"),
            Bound(StrategyDimension.Topology, "a prefix tree of trie nodes", "prefix tree"),
            Bound(StrategyDimension.Storage, "each node keeps a slot per letter of the alphabet", "dense slots per node"),
            NotApplicable(StrategyDimension.Balance, "a trie has no balancing policy; its shape is the keys' prefixes"),
            Bound(StrategyDimension.Access, "a labeled transition lookup follows one letter through the child store", "labeled transition lookup"),
            Bound(StrategyDimension.Workspace, "the trie nodes and their child stores hold the prefixes", "trie nodes"),
            Bound(StrategyDimension.Execution, "walk the probe's letters from the root", "root-to-probe walk")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("GeneralTransitionTree", "GeneralTransitionTree",
            Select(StrategyDimension.Identity, "dense state indices"),
            Select(StrategyDimension.Topology, "labeled transition tree"),
            Select(StrategyDimension.Storage, "transition maps per state"),
            Select(StrategyDimension.Access, "labeled transition lookup"),
            Select(StrategyDimension.Workspace, "state transition maps"),
            Select(StrategyDimension.Execution, "root-to-probe walk")),
        Configure("PrefixTrie", "PrefixTrie",
            Select(StrategyDimension.Identity, "trie node references"),
            Select(StrategyDimension.Topology, "prefix tree"),
            Select(StrategyDimension.Storage, "dense slots per node"),
            Select(StrategyDimension.Access, "labeled transition lookup"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "root-to-probe walk")),
    ];
}
