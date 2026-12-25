using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Experiments.Families.Timed;

// The rate-limiting policies (program S; phase 5): the token bucket and GCRA, which answer as one model from two
// representations and run TokenBucketLimiterLawTests, and the sliding window with a running total at the same average
// rate, which answers differently by design and is covered by the sliding-window limiter family's law suite. Each
// configuration runs the rate-limit policy benchmark.
/// <summary>The rate-limiting policy family's configurations.</summary>
[Family(typeof(IRateLimiter), LawSuite = "TokenBucketLimiterLawTests", Benchmark = "RateLimitPolicyBenchmarks", Incomparable = "the sliding window forgets an admission one window later, where the token bucket admits a burst and then one event per interval")]
public static class RateLimitPolicyConfigurations
{
    private const string NoLawSuite = "the sliding-window policy is covered by the sliding-window limiter family's law suite; this family's token-bucket suite does not run it";

    /// <summary>The bucket of tokens with its partial-token remainder, the baseline.</summary>
    /// <param name="burst">The largest burst the limiter admits.</param>
    /// <param name="unitsPerToken">How many time units each token takes to arrive.</param>
    /// <returns>A token-bucket limiter.</returns>
    [Configuration("Bucket", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true, ArmName = "TokenBucket",
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static TokenBucketLimiter Bucket(int burst, int unitsPerToken) => new(burst, unitsPerToken);

    /// <summary>GCRA, one theoretical arrival time.</summary>
    /// <param name="burst">The largest burst the limiter admits.</param>
    /// <param name="unitsPerToken">How many time units each token takes to arrive.</param>
    /// <returns>A GCRA limiter.</returns>
    [Configuration("Gcra", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GcraLimiter Gcra(int burst, int unitsPerToken) => new(burst, unitsPerToken);

    /// <summary>The sliding window with a running total.</summary>
    /// <param name="limit">The most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans.</param>
    /// <returns>A sliding-window limiter.</returns>
    [Configuration("SlidingWindow", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Comparable = false, Reason = NoLawSuite,
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RunningTotalRingLimiter SlidingWindow(int limit, int windowLength) => new(limit, windowLength);
}
