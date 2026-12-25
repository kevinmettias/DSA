using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Tries;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class TrieKeyDimensions() : FamilyDimensions(typeof(TrieKeyConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("TrieKeySet",
            Rung.Closed,
            "A key set stored in a prefix trie selected by key kind, alphabet and child storage.",
            Open(StrategyDimension.Identity, "keys are text words or int bits", "text words over an alphabet", "int bits"),
            Bound(StrategyDimension.Topology, "a prefix trie", "prefix trie"),
            Open(StrategyDimension.Storage, "the trie child storage", "dense slots", "packed slots", "hashed children", "binary text dense slots", "inline binary store", "two-field binary store"),
            NotApplicable(StrategyDimension.Balance, "a trie has no tree shape to balance"),
            Bound(StrategyDimension.Access, "prefix navigation", "prefix navigation"),
            Open(StrategyDimension.Algebra, "the key alphabet", "English lowercase alphabet", "binary text alphabet", "32-bit integer bits"),
            Bound(StrategyDimension.Workspace, "trie nodes", "trie nodes"),
            Bound(StrategyDimension.Execution, "key add and lookup", "key add and lookup")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("OverDenseSlots", "TrieKeySet",
            Select(StrategyDimension.Identity, "text words over an alphabet"),
            Select(StrategyDimension.Topology, "prefix trie"),
            Select(StrategyDimension.Storage, "dense slots"),
            Select(StrategyDimension.Access, "prefix navigation"),
            Select(StrategyDimension.Algebra, "English lowercase alphabet"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "key add and lookup")),
        Configure("OverPackedSlots", "TrieKeySet",
            Select(StrategyDimension.Identity, "text words over an alphabet"),
            Select(StrategyDimension.Topology, "prefix trie"),
            Select(StrategyDimension.Storage, "packed slots"),
            Select(StrategyDimension.Access, "prefix navigation"),
            Select(StrategyDimension.Algebra, "English lowercase alphabet"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "key add and lookup")),
        Configure("OverHashedChildren", "TrieKeySet",
            Select(StrategyDimension.Identity, "text words over an alphabet"),
            Select(StrategyDimension.Topology, "prefix trie"),
            Select(StrategyDimension.Storage, "hashed children"),
            Select(StrategyDimension.Access, "prefix navigation"),
            Select(StrategyDimension.Algebra, "English lowercase alphabet"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "key add and lookup")),
        Configure("OverBinaryText", "TrieKeySet",
            Select(StrategyDimension.Identity, "text words over an alphabet"),
            Select(StrategyDimension.Topology, "prefix trie"),
            Select(StrategyDimension.Storage, "binary text dense slots"),
            Select(StrategyDimension.Access, "prefix navigation"),
            Select(StrategyDimension.Algebra, "binary text alphabet"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "key add and lookup")),
        Configure("OverInt32Bits", "TrieKeySet",
            Select(StrategyDimension.Identity, "int bits"),
            Select(StrategyDimension.Topology, "prefix trie"),
            Select(StrategyDimension.Storage, "inline binary store"),
            Select(StrategyDimension.Access, "prefix navigation"),
            Select(StrategyDimension.Algebra, "32-bit integer bits"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "key add and lookup")),
        Configure("OverTwoFieldBits", "TrieKeySet",
            Select(StrategyDimension.Identity, "int bits"),
            Select(StrategyDimension.Topology, "prefix trie"),
            Select(StrategyDimension.Storage, "two-field binary store"),
            Select(StrategyDimension.Access, "prefix navigation"),
            Select(StrategyDimension.Algebra, "32-bit integer bits"),
            Select(StrategyDimension.Workspace, "trie nodes"),
            Select(StrategyDimension.Execution, "key add and lookup")),
    ];
}
