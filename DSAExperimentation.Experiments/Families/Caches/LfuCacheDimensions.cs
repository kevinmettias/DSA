using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Caches;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class LfuCacheDimensions() : FamilyDimensions(typeof(LfuCacheConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("LfuCache",
            Rung.FullySpecialized,
            "A hash map beside frequency buckets evicts the least frequently used entry.",
            Bound(StrategyDimension.Identity, "keys are int values", "integer keys"),
            Bound(StrategyDimension.Storage, "a hash map plus count buckets holds the entries", "hash map and count buckets"),
            NotApplicable(StrategyDimension.Balance, "eviction is frequency order, not a tree balance policy"),
            Bound(StrategyDimension.Access, "a key is found by hash map lookup", "map lookup by key"),
            Bound(StrategyDimension.Workspace, "entries carry bucket membership", "entries with bucket membership"),
            Bound(StrategyDimension.Execution, "move an accessed entry to its next frequency bucket and evict the least", "bucket frequency update")),
        Template("PolicyCache",
            Rung.StaticallyComposed,
            "Composes a hash-map cache with an injected LFU eviction policy over a bucket, AVL tree or skip list.",
            Bound(StrategyDimension.Identity, "keys are int values", "integer keys"),
            Open(StrategyDimension.Storage, "the policy keeps counts in a bucket policy or a ranked order over an ordered set", "bucket policy", "ranked LFU over AVL tree", "ranked LFU over skip list"),
            NotApplicable(StrategyDimension.Balance, "the eviction policy decides frequency order; no balancing policy belongs to the cache contract"),
            Bound(StrategyDimension.Access, "a key is found by hash map lookup and its use recorded in the policy", "map lookup by key and policy update"),
            Bound(StrategyDimension.Workspace, "a hash map and the policy's order structure hold the entries", "hash map and policy structure"),
            Bound(StrategyDimension.Execution, "select the victim through the composed eviction policy", "policy victim selection")),
        Template("ScanCache",
            Rung.ProblemMinimal,
            "Parallel arrays scanned for a key and for the least frequently used entry.",
            Bound(StrategyDimension.Identity, "keys are int values", "integer keys"),
            Bound(StrategyDimension.Storage, "plain key, value and rank arrays, a rank being the uses and the last of them", "plain arrays"),
            NotApplicable(StrategyDimension.Balance, "parallel arrays have no shape to balance"),
            Bound(StrategyDimension.Access, "a key is found by linear scan", "linear scan for key"),
            Bound(StrategyDimension.Workspace, "three arrays hold keys, values and ranks", "three arrays"),
            Bound(StrategyDimension.Execution, "scan to update a count and choose the least frequent", "scan for count and least frequent")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Dedicated", "LfuCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "hash map and count buckets"),
            Select(StrategyDimension.Access, "map lookup by key"),
            Select(StrategyDimension.Workspace, "entries with bucket membership"),
            Select(StrategyDimension.Execution, "bucket frequency update")),
        Configure("BucketPolicy", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "bucket policy"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("RanksInAvlTree", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "ranked LFU over AVL tree"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("RanksInSkipList", "PolicyCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "ranked LFU over skip list"),
            Select(StrategyDimension.Access, "map lookup by key and policy update"),
            Select(StrategyDimension.Workspace, "hash map and policy structure"),
            Select(StrategyDimension.Execution, "policy victim selection")),
        Configure("ScannedArrays", "ScanCache",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Storage, "plain arrays"),
            Select(StrategyDimension.Access, "linear scan for key"),
            Select(StrategyDimension.Workspace, "three arrays"),
            Select(StrategyDimension.Execution, "scan for count and least frequent")),
    ];
}
