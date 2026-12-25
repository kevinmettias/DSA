using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Experiments.Families.RangeQueries;

// The range-add, range-sum structures (program S; phase 5, extending the declarations to the core DSA families): the
// range Fenwick tree over its product group, the lazy segment tree, the difference trees over the general and the
// dedicated point-add Fenwick trees and over square-root blocks, the dedicated sum range tree and the plain array, each
// running RangeAddRangeQueryContractTests.
/// <summary>The range-add range-query family's configurations.</summary>
[Family(typeof(IRangeAddRangeQuery<long>), LawSuite = "RangeAddRangeQueryContractTests", Benchmark = "RangeAddImplementationBenchmarks")]
public static class RangeAddRangeQueryConfigurations
{
    /// <summary>The Fenwick tree over the product group of differences and weighted differences.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("RangeFenwick", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static RangeFenwickTree<long, Addition<long>> RangeFenwick(int count) => new(count);

    /// <summary>The lazy segment tree under range-add, range-sum.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("LazySegment", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static LazySumSegmentTree<long> LazySegment(int count) => new(count);

    /// <summary>The difference sequences in two Fenwick trees under addition.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("DifferencesInFenwickTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DifferenceTrees<long, FenwickTree<long, Addition<long>>> DifferencesInFenwickTrees(int count) =>
        new(count, length => new(length));

    /// <summary>The difference sequences in two dedicated sum Fenwick trees.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("DifferencesInSumFenwickTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DifferenceTrees<long, SumFenwickTree<long>> DifferencesInSumFenwickTrees(int count) =>
        new(count, length => new(length));

    /// <summary>The difference sequences in two square-root block decompositions.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("DifferencesInSqrtBlocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DifferenceTrees<long, SqrtBlocks<long, Addition<long>>> DifferencesInSqrtBlocks(int count) =>
        new(count, length => new SqrtBlocks<long, Addition<long>>(new long[length]));

    /// <summary>The two difference arrays written by hand.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("SumRangeFenwick", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SumRangeFenwickTree<long> SumRangeFenwick(int count) => new(count);

    /// <summary>The plain array.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <returns>An empty structure.</returns>
    [Configuration("PlainArray", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static RangeAddArray<long> PlainArray(int count) => new(count);
}
