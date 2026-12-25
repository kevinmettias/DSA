using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Experiments.Families.RangeQueries;

// The point-add range-query experiment (program S; phase 5): every implementation of IPointAddRangeQuery under
// addition run through one script of a point addition then a range sum per position - the Fenwick tree (the
// baseline), the dedicated sum Fenwick tree, the segment tree, the dedicated sum segment tree and the bottom-up tree
// each made to accumulate, the square-root blocks, and the plain array. Construction is in every row. The experiment
// has no generic contract suite of its own; its harness tests hold the arms to one another, so its configurations are
// admitted to the benchmark alone.
/// <summary>The point-add range-query family's configurations.</summary>
[Family(typeof(IPointAddRangeQuery<int>), Benchmark = "PointAddImplementationBenchmarks")]
public static class PointAddRangeQueryConfigurations
{
    private const string NoLawSuite = "the point-add range-query experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>The Fenwick tree, the baseline.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("Fenwick", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static FenwickTree<int, Addition<int>> Fenwick(int[] values) => new(values);

    /// <summary>The dedicated sum Fenwick tree.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("SumFenwick", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SumFenwickTree<int> SumFenwick(int[] values) => new(values);

    /// <summary>The segment tree made to accumulate point assignments as point additions.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("AccumulatingSegmentTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PointAssignAsPointAdd<int, Addition<int>, SegmentTree<int, Addition<int>>> AccumulatingSegmentTree(int[] values) =>
        new(new(values));

    /// <summary>The dedicated sum segment tree made to accumulate point assignments as point additions.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("AccumulatingSumSegmentTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>> AccumulatingSumSegmentTree(int[] values) =>
        new(new(values));

    /// <summary>The bottom-up segment tree made to accumulate point assignments as point additions.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("AccumulatingBottomUp", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PointAssignAsPointAdd<int, Addition<int>, BottomUpSegmentTree<int, Addition<int>>> AccumulatingBottomUp(int[] values) =>
        new(new(values));

    /// <summary>The square-root blocks.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("SqrtBlocks", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SqrtBlocks<int, Addition<int>> SqrtBlocks(int[] values) => new(values);

    /// <summary>The plain array.</summary>
    /// <param name="values">The sequence's initial values.</param>
    /// <returns>A structure over the values.</returns>
    [Configuration("PlainArray", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PointAddArray<int, Addition<int>> PlainArray(int[] values) => new(values);
}
