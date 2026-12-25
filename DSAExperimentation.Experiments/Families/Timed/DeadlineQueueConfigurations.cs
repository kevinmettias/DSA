using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Experiments.Families.Timed;

// The deadline queues (program S; phase 5, P5.1): the dedicated binary heap of deadlines, the general queue over any
// priority queue of entries, the bucketed ring, and the scanned list. Only the ring reads the horizon its factory takes.
/// <summary>The deadline queue family's configurations.</summary>
[Family(typeof(IDeadlineQueue<int>), LawSuite = "DeadlineQueueLawTests", Benchmark = "DeadlineQueueImplementationBenchmarks")]
public static class DeadlineQueueConfigurations
{
    /// <summary>The dedicated binary heap of deadlines.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BinaryHeapFixed", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static DeadlineQueue<int> BinaryHeapFixed() => new();

    /// <summary>The general queue over the library's binary heap of entries.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BinaryHeapEntries", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PriorityDeadlineQueue<int, Heap<DeadlineEntry<int>, DeadlineOrder<int>>> BinaryHeapEntries() => new(new());

    /// <summary>The general queue over the pairing heap of entries.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("PairingHeapEntries", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>> PairingHeapEntries() => new(new());

    /// <summary>The general queue over the skew heap of entries.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("SkewHeapEntries", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>> SkewHeapEntries() => new(new());

    /// <summary>The general queue over the binomial heap of entries.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BinomialHeapEntries", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PriorityDeadlineQueue<int, BinomialHeap<DeadlineEntry<int>, DeadlineOrder<int>>> BinomialHeapEntries() => new(new());

    /// <summary>The bucketed ring of deadlines.</summary>
    /// <param name="horizon">How far ahead a deadline may lie.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("Buckets", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BucketedDeadlineQueue<int> Buckets(int horizon) => new(horizon);

    /// <summary>The scanned list of deadlines.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("ScannedList", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScanDeadlineQueue<int> ScannedList() => new();
}
