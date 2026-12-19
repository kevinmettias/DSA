using DSAExperimentation.Algorithms.Sequences.StringMatching;
using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.PatternSets;

// The multi-pattern matchers (program S; phase 5): the Aho-Corasick automaton, one search per pattern under the
// prefix function, the Z-function and the rolling hash, the length buckets and the naive comparison, each running
// MultiPatternMatcherContractTests.
/// <summary>The multi-pattern matcher family's configurations.</summary>
[Family(typeof(IMultiPatternMatcher), LawSuite = "MultiPatternMatcherContractTests", Benchmark = "MultiPatternImplementationBenchmarks", SecondBenchmark = "MultiPatternUseBenchmarks")]
public static class MultiPatternMatcherConfigurations
{
    /// <summary>The Aho-Corasick automaton.</summary>
    /// <param name="patterns">The patterns to match.</param>
    /// <returns>A matcher for the patterns.</returns>
    [Configuration("Automaton", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static AhoCorasick Automaton(IEnumerable<string> patterns) => new(patterns);

    /// <summary>One prefix-function search per pattern.</summary>
    /// <param name="patterns">The patterns to match.</param>
    /// <returns>A matcher for the patterns.</returns>
    [Configuration("PerPatternPrefixFunction", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PerPatternMatcher<PrefixFunctionPatternSearch> PerPatternPrefixFunction(IEnumerable<string> patterns) => new(patterns);

    /// <summary>One Z-function search per pattern.</summary>
    /// <param name="patterns">The patterns to match.</param>
    /// <returns>A matcher for the patterns.</returns>
    [Configuration("PerPatternZFunction", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PerPatternMatcher<ZFunctionPatternSearch> PerPatternZFunction(IEnumerable<string> patterns) => new(patterns);

    /// <summary>One rolling-hash search per pattern.</summary>
    /// <param name="patterns">The patterns to match.</param>
    /// <returns>A matcher for the patterns.</returns>
    [Configuration("PerPatternRollingHash", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PerPatternMatcher<RollingHashPatternSearch> PerPatternRollingHash(IEnumerable<string> patterns) => new(patterns);

    /// <summary>The patterns bucketed by length under the rolling hash.</summary>
    /// <param name="patterns">The patterns to match.</param>
    /// <returns>A matcher for the patterns.</returns>
    [Configuration("LengthBuckets", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LengthBucketMatcher LengthBuckets(IEnumerable<string> patterns) => new(patterns);

    /// <summary>Every pattern compared at every position.</summary>
    /// <param name="patterns">The patterns to match.</param>
    /// <returns>A matcher for the patterns.</returns>
    [Configuration("Naive", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static NaivePatternMatcher Naive(IEnumerable<string> patterns) => new(patterns);
}
