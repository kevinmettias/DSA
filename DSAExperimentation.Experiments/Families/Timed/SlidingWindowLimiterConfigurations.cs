using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Mechanisms.RateLimiters;

namespace DSAExperimentation.Experiments.Families.Timed;

// The sliding-window limiters (program S; phase 5): the ring of per-moment slots summed on each call or kept as a
// running total, and the log of admission moments in three bounded queues - the fixed array, the bounded deque
// restricted to a queue, and the linked queue with a cap. Each runs SlidingWindowLimiterLawTests and the
// sliding-window limiter benchmark.
/// <summary>The sliding-window limiter family's configurations.</summary>
[Family(typeof(ISlidingWindowLimiter), LawSuite = "SlidingWindowLimiterLawTests", Benchmark = "SlidingWindowLimiterBenchmarks")]
public static class SlidingWindowLimiterConfigurations
{
    /// <summary>The ring of one slot per moment in the window.</summary>
    /// <param name="limit">The most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans.</param>
    /// <returns>A limiter over the window.</returns>
    [Configuration("Ring", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SlidingWindowLimiter Ring(int limit, int windowLength) => new(limit, windowLength);

    /// <summary>The ring with its window's admissions kept as a running total.</summary>
    /// <param name="limit">The most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans.</param>
    /// <returns>A limiter over the window.</returns>
    [Configuration("RunningTotalRing", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RunningTotalRingLimiter RunningTotalRing(int limit, int windowLength) => new(limit, windowLength);

    /// <summary>The log in the fixed-array bounded queue.</summary>
    /// <param name="limit">The most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans.</param>
    /// <returns>A limiter over the window.</returns>
    [Configuration("LogInFixedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SlidingWindowLogLimiter<BoundedQueue<int>> LogInFixedArray(int limit, int windowLength) =>
        new(new BoundedQueue<int>(limit), windowLength);

    /// <summary>The log in the bounded deque restricted to a queue.</summary>
    /// <param name="limit">The most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans.</param>
    /// <returns>A limiter over the window.</returns>
    [Configuration("LogInBoundedDeque", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SlidingWindowLogLimiter<BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>> LogInBoundedDeque(int limit, int windowLength) =>
        new(new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(limit)), windowLength);

    /// <summary>The log in the linked queue with a cap.</summary>
    /// <param name="limit">The most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans.</param>
    /// <returns>A limiter over the window.</returns>
    [Configuration("LogInCappedLinkedQueue", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SlidingWindowLogLimiter<CappedQueue<int, LinkedQueue<int>>> LogInCappedLinkedQueue(int limit, int windowLength) =>
        new(new CappedQueue<int, LinkedQueue<int>>(limit, new()), windowLength);
}
