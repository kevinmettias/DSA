using DSAExperimentation.DataStructures.Associative.Intervals;
using DSAExperimentation.DataStructures.Capabilities.Intervals;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Intervals;

// The interval collections (program S; phase 5): the merged interval set, the interval search tree, coverage counts in
// the range Fenwick tree, the dedicated sum range tree, the lazy segment tree, difference trees and the plain array,
// and the scanned list, each running IntervalOverlapsContractTests.
/// <summary>The interval overlap family's configurations.</summary>
[Family(typeof(IIntervalOverlaps<int>), LawSuite = "IntervalOverlapsContractTests", Benchmark = "IntervalOverlapImplementationBenchmarks", SecondBenchmark = "IntervalOverlapUseBenchmarks", Preparation = "Filled")]
public static class IntervalOverlapConfigurations
{
    /// <summary>The merged, sorted interval set.</summary>
    /// <returns>An empty interval collection.</returns>
    [Configuration("Merged", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static IntervalSet<int> Merged() => new();

    /// <summary>The interval search tree.</summary>
    /// <param name="treeSeed">The seed the tree's priorities are drawn from.</param>
    /// <returns>An empty interval collection.</returns>
    [Configuration("Tree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static IntervalSearchTreeOverlaps Tree(int treeSeed) => new(new Random(treeSeed));

    /// <summary>Coverage counts in the range Fenwick tree.</summary>
    /// <param name="universe">How many points the universe holds.</param>
    /// <returns>An empty interval collection.</returns>
    [Configuration("CoverageInRangeFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static CoverageOverlaps<RangeFenwickTree<long, Addition<long>>> CoverageInRangeFenwick(int universe) =>
        new(universe, length => new(length));

    /// <summary>Coverage counts in the dedicated sum range Fenwick tree.</summary>
    /// <param name="universe">How many points the universe holds.</param>
    /// <returns>An empty interval collection.</returns>
    [Configuration("CoverageInSumRangeFenwick", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static CoverageOverlaps<SumRangeFenwickTree<long>> CoverageInSumRangeFenwick(int universe) =>
        new(universe, length => new(length));

    /// <summary>Coverage counts in the lazy segment tree.</summary>
    /// <param name="universe">How many points the universe holds.</param>
    /// <returns>An empty interval collection.</returns>
    [Configuration("CoverageInLazySegment", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static CoverageOverlaps<LazySumSegmentTree<long>> CoverageInLazySegment(int universe) =>
        new(universe, length => new(length));

    /// <summary>Coverage counts in two difference trees over the dedicated sum Fenwick tree.</summary>
    /// <param name="universe">How many points the universe holds.</param>
    /// <returns>An empty interval collection.</returns>
    [Configuration("CoverageInDifferenceTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static CoverageOverlaps<DifferenceTrees<long, SumFenwickTree<long>>> CoverageInDifferenceTrees(int universe) =>
        new(universe, length => new(length, count => new(count)));

    /// <summary>Coverage counts in the plain array.</summary>
    /// <param name="universe">How many points the universe holds.</param>
    /// <returns>An empty interval collection.</returns>
    [Configuration("CoverageInArray", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static CoverageOverlaps<RangeAddArray<long>> CoverageInArray(int universe) =>
        new(universe, length => new(length));

    /// <summary>The scanned list.</summary>
    /// <returns>An empty interval collection.</returns>
    [Configuration("Listed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static IntervalList<int> Listed() => new();
}
