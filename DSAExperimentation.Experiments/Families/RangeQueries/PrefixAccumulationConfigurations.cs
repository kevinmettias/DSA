using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

namespace DSAExperimentation.Experiments.Families.RangeQueries;

// The prefix-accumulation range-query experiment (ARCHITECTURE 21.10): one fixed sequence queried over seeded
// ranges through the general scan, the stored prefix totals, the general Fenwick tree and the dedicated sum Fenwick
// tree. The four configurations answer the same fixed-sequence range queries; the row is how each stores or derives
// the partials it combines.
/// <summary>The prefix-accumulation range-query family's configurations.</summary>
[Family(typeof(IRangeQuery<int>), LawSuite = "PrefixAccumulationContractTests", Benchmark = "PrefixAccumulationBenchmarks")]
public static class PrefixAccumulationConfigurations
{
    /// <summary>The plain-array scan, the baseline.</summary>
    /// <param name="values">The sequence's values.</param>
    /// <returns>A fixed-sequence range query.</returns>
    [Configuration("Scan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static PointAddArray<int, Addition<int>> Scan(int[] values) => new(values);

    /// <summary>The stored prefix totals.</summary>
    /// <param name="values">The sequence's values.</param>
    /// <returns>A fixed-sequence range query.</returns>
    [Configuration("PrefixSums", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static PrefixSums<int, Addition<int>> PrefixSums(int[] values) => new(values);

    /// <summary>The general Fenwick tree over addition.</summary>
    /// <param name="values">The sequence's values.</param>
    /// <returns>A fixed-sequence range query.</returns>
    [Configuration("Fenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static FenwickTree<int, Addition<int>> Fenwick(int[] values) => new(values);

    /// <summary>The dedicated sum Fenwick tree.</summary>
    /// <param name="values">The sequence's values.</param>
    /// <returns>A fixed-sequence range query.</returns>
    [Configuration("SumFenwick", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SumFenwickTree<int> SumFenwick(int[] values) => new(values);
}
