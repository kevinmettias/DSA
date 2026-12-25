using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Products.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Transitions.Retention.Expiry;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Experiments.Families.Timed;

// The expiring sets (program S; phase 5, P5.1): the dedicated set, the deadline cache's lives, the general set with its
// lives in any deadline queue or any removable ordered set of (expiry, sequence) pairs, and the scanned list. Each factory
// takes the lifetime every key is given, as the law suite constructs it.
/// <summary>The expiring set family's configurations.</summary>
[Family(typeof(IExpiringSet<int>), LawSuite = "ExpiringSetLawTests", Benchmark = "ExpiringSetImplementationBenchmarks")]
public static class ExpiringSetConfigurations
{
    /// <summary>The dedicated expiring set.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static ExpiringSet<int> Dedicated(int timeToLive) => new(timeToLive);

    /// <summary>The deadline cache's lives.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("DeadlineCacheLives", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static TtlSet<int> DeadlineCacheLives(int timeToLive) => new(timeToLive);

    /// <summary>The general set with its lives in the dedicated binary heap of deadlines.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("LivesInDeadlineHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static QueueExpirySet<int, DeadlineQueue<int>> LivesInDeadlineHeap(int timeToLive) => new(timeToLive, new());

    /// <summary>The general set with its lives in the bucketed ring.</summary>
    /// <param name="timeToLive">How long a key lives, also the ring's horizon.</param>
    /// <returns>An empty set.</returns>
    [Configuration("LivesInBuckets", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static QueueExpirySet<int, BucketedDeadlineQueue<int>> LivesInBuckets(int timeToLive) => new(timeToLive, new(timeToLive));

    /// <summary>The general set with its lives in the general queue over the pairing heap.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("LivesInPairingDeadlines", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static QueueExpirySet<int, PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>> LivesInPairingDeadlines(
        int timeToLive) => new(timeToLive, new(new()));

    /// <summary>The general set with its lives in the scanned list of deadlines.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("LivesInScannedDeadlines", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static QueueExpirySet<int, ScanDeadlineQueue<int>> LivesInScannedDeadlines(int timeToLive) => new(timeToLive, new());

    /// <summary>The general set with its lives in the AVL tree.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("LivesInAvlTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>> LivesInAvlTree(int timeToLive) => new(timeToLive, new());

    /// <summary>The general set with its lives in the skip list.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <param name="towers">The stream the skip list draws its towers from.</param>
    /// <returns>An empty set.</returns>
    [Configuration("LivesInSkipList", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static OrderedExpirySet<int, SkipList<(int Expiry, long Sequence)>> LivesInSkipList(int timeToLive, Random towers) =>
        new(timeToLive, new SkipList<(int Expiry, long Sequence)>(towers));

    /// <summary>The scanned list.</summary>
    /// <param name="timeToLive">How long a key lives.</param>
    /// <returns>An empty set.</returns>
    [Configuration("ScannedList", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ScanExpiringSet<int> ScannedList(int timeToLive) => new(timeToLive);
}
