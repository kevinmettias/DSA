using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Experiments.Families.SubstringIndexes;

// The common-prefix queries (program S; phase 5, extending the declarations to the core DSA families): the suffix array
// over a segment tree, over the bottom-up segment tree and over a sparse table, the rolling hash searched by length and
// the direct comparison, each running CommonPrefixContractTests.
/// <summary>The common-prefix query family's configurations.</summary>
[Family(typeof(ICommonPrefixQueries), LawSuite = "CommonPrefixContractTests", Benchmark = "CommonPrefixImplementationBenchmarks", SecondBenchmark = "CommonPrefixUseBenchmarks")]
public static class CommonPrefixConfigurations
{
    /// <summary>The suffix array over a segment tree's range minimum.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>Queries over the text.</returns>
    [Configuration("SuffixArrayOverSegmentTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LongestCommonPrefixQueries<SegmentTree<int, Minimum<int>>> SuffixArrayOverSegmentTree(string text) =>
        new(new SuffixArray(text), values => new(values));

    /// <summary>The suffix array over the bottom-up segment tree's range minimum.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>Queries over the text.</returns>
    [Configuration("SuffixArrayOverBottomUpTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LongestCommonPrefixQueries<BottomUpSegmentTree<int, Minimum<int>>> SuffixArrayOverBottomUpTree(string text) =>
        new(new SuffixArray(text), values => new(values));

    /// <summary>The suffix array over a sparse table's range minimum.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>Queries over the text.</returns>
    [Configuration("SuffixArrayOverSparseTable", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LongestCommonPrefixQueries<SparseTable<int, Minimum<int>>> SuffixArrayOverSparseTable(string text) =>
        new(new SuffixArray(text), values => new(values));

    /// <summary>The rolling hash searched by length.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>Queries over the text.</returns>
    [Configuration("Hashed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static HashedCommonPrefix Hashed(string text) => new(text);

    /// <summary>The direct comparison.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>Queries over the text.</returns>
    [Configuration("Direct", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static DirectCommonPrefix Direct(string text) => new(text);
}
