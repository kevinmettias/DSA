using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Products.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Experiments.Families.Caches;

// The least-recently-used caches (program S; phase 5, P5.1): the dedicated cache, the policy cache over the linked
// eviction policy or over stamps in any removable ordered set, and the scanned arrays. The LFU caches share the cache
// contract and are told apart by their own law suite and benchmark.
/// <summary>The LRU cache family's configurations.</summary>
[Family(typeof(ICache<int, int>), LawSuite = "LruCacheContractTests", Benchmark = "LruCacheImplementationBenchmarks")]
public static class LruCacheConfigurations
{
    /// <summary>The dedicated LRU cache.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LruCache<int, int> Dedicated(int capacity) => new(capacity);

    /// <summary>The policy cache over the linked LRU policy.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("LinkedPolicy", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, LruEvictionPolicy<int>> LinkedPolicy(int capacity) => new(capacity, new());

    /// <summary>The policy cache over stamps in the AVL tree.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("StampsInAvlTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>> StampsInAvlTree(int capacity) =>
        new(capacity, new(new AvlTree<long>()));

    /// <summary>The policy cache over stamps in the treap.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <param name="priorities">The stream the treap draws its priorities from.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("StampsInTreap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, RankedEvictionPolicy<int, long, Treap<long>, LastUse>> StampsInTreap(int capacity, Random priorities) =>
        new(capacity, new(new Treap<long>(priorities)));

    /// <summary>The policy cache over stamps in the skip list.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <param name="towers">The stream the skip list draws its towers from.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("StampsInSkipList", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, RankedEvictionPolicy<int, long, SkipList<long>, LastUse>> StampsInSkipList(int capacity, Random towers) =>
        new(capacity, new(new SkipList<long>(towers)));

    /// <summary>The scanned arrays.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("ScannedArrays", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScanCache<int, int, long, LastUse> ScannedArrays(int capacity) => new(capacity);
}
