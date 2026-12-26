using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Caches;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class LruCacheDimensions() : FamilyDimensions(typeof(LruCacheConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("LruCache",
            Rung.FullySpecialized,
            "A hash map beside an intrusive recency list moves a used entry to the head and evicts the tail.",
            Bound(StrategyDimension.Identity, "keys are int values", "integer keys"),
            Bound(StrategyDimension.Storage, "a hash map holds entries linked in recency order", "hash map with intrusive recency list"),
            NotApplicable(StrategyDimension.Balance, "eviction is recency order, not a tree balance policy"),
            Bound(StrategyDimension.Access, "a key is found by hash map lookup", "map lookup by key"),
            Bound(StrategyDimension.Workspace, "entries carry recency links", "entries with recency links"),
            Bound(StrategyDimension.Execution, "move an accessed entry to the head and evict the tail", "linked recency update")),
        Template("PolicyCache",
            Rung.StaticallyComposed,
            "Composes a hash-map cache with an injected eviction policy; the policy's ordered set is open.",
            Bound(StrategyDimension.Identity, "keys are int values", "integer keys"),
            Open(StrategyDimension.Storage, "the eviction policy chooses a linked policy or a stamped order over an ordered set", "linked policy map", "stamped LRU over AVL tree", "stamped LRU over treap", "stamped LRU over skip list"),
            NotApplicable(StrategyDimension.Balance, "the eviction policy decides recency order; no balancing policy belongs to the cache contract"),
            Bound(StrategyDimension.Access, "a key is found by hash map lookup and its use recorded in the policy", "map lookup by key and policy update"),
            Bound(StrategyDimension.Workspace, "a hash map and the policy's order structure hold the entries", "hash map and policy structure"),
            Bound(StrategyDimension.Execution, "select the victim through the composed eviction policy", "policy victim selection")),
        Template("ScanCache",
            Rung.ProblemMinimal,
            "Parallel arrays scanned for a key's recency and for the least recent entry.",
            Bound(StrategyDimension.Identity, "keys are int values", "integer keys"),
            Bound(StrategyDimension.Storage, "plain key, value and rank arrays, a rank being the last use", "plain arrays"),
            NotApplicable(StrategyDimension.Balance, "parallel arrays have no shape to balance"),
            Bound(StrategyDimension.Access, "a key is found by linear scan", "linear scan for key"),
            Bound(StrategyDimension.Workspace, "three arrays hold keys, values and ranks", "three arrays"),
            Bound(StrategyDimension.Execution, "scan for a use and evict the least recent", "scan for use and evict least recent")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Dedicated", "LruCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "hash map with intrusive recency list"),
            Select(StrategyDimension.Access, "map lookup by key"),
            Select(StrategyDimension.Workspace, "entries with recency links"),
            Select(StrategyDimension.Execution, "linked recency update")),
        Configure("LinkedPolicy", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "linked policy map"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("StampsInAvlTree", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "stamped LRU over AVL tree"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("StampsInTreap", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "stamped LRU over treap"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("StampsInSkipList", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "stamped LRU over skip list"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("ScannedArrays", "ScanCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "plain arrays"),
            Select(StrategyDimension.Access, "linear scan for key"),
            Select(StrategyDimension.Workspace, "three arrays"),
            Select(StrategyDimension.Execution, "scan for use and evict least recent")),
    ];
}
