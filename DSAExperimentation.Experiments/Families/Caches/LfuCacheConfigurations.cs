using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Products.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Experiments.Families.Caches;

// The least-frequently-used caches (program S; phase 5, P5.1): the dedicated cache, the policy cache over the bucketed
// eviction policy or over ranks in any removable ordered set, and the scanned arrays. They share the cache contract with
// the LRU caches and are told apart by their own law suite and benchmark.
/// <summary>The LFU cache family's configurations.</summary>
[Family(typeof(ICache<int, int>), LawSuite = "LfuCacheContractTests", Benchmark = "LfuCacheImplementationBenchmarks")]
public static class LfuCacheConfigurations
{
    /// <summary>The dedicated LFU cache.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LfuCache<int, int> Dedicated(int capacity) => new(capacity);

    /// <summary>The policy cache over the bucketed LFU policy.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("BucketPolicy", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, LfuEvictionPolicy<int>> BucketPolicy(int capacity) => new(capacity, new());

    /// <summary>The policy cache over ranks in the AVL tree.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("RanksInAvlTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>> RanksInAvlTree(int capacity) =>
        new(capacity, new(new AvlTree<(long Count, long Tick)>()));

    /// <summary>The policy cache over ranks in the skip list.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <param name="towers">The stream the skip list draws its towers from.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("RanksInSkipList", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PolicyCache<int, int, RankedEvictionPolicy<int, (long Count, long Tick), SkipList<(long Count, long Tick)>, UseCount>> RanksInSkipList(int capacity, Random towers) =>
        new(capacity, new(new SkipList<(long Count, long Tick)>(towers)));

    /// <summary>The scanned arrays.</summary>
    /// <param name="capacity">How many entries it holds.</param>
    /// <returns>An empty cache.</returns>
    [Configuration("ScannedArrays", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScanCache<int, int, (long Count, long Tick), UseCount> ScannedArrays(int capacity) => new(capacity);
}
