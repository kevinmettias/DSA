using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Experiments.Families.RangeQueries;

// The dynamic rectangle benchmark cells (program S; phase 5): the seven point-add structures run through one script
// of a cell's delta then a rectangle's total per step - the two-dimensional Fenwick tree (the baseline), row Fenwick
// trees fixed and over general rows over Fenwick, sum Fenwick, square-root-block and accumulating sum segment tree
// rows, and the scan. Their law coverage lives in RectangleQueryConfigurations; this family declares the benchmark
// cells alone.
/// <summary>The point-add rectangle benchmark family's configurations.</summary>
[Family(typeof(IPointAddRectangleQuery<int>), Benchmark = "PointAddRectangleQueryBenchmarks")]
public static class PointAddRectangleQueryConfigurations
{
    private const string NoLawSuite = "the structures' law coverage lives in RectangleQueryConfigurations; this family declares the dynamic rectangle benchmark cells";

    /// <summary>The two-dimensional Fenwick tree, the baseline.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("MatrixFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static MatrixFenwickTree<int, Addition<int>> MatrixFenwick(int[][] rows) => new(rows);

    /// <summary>One Fenwick tree per row.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static RowFenwickTrees<int, Addition<int>> RowFenwick(int[][] rows) => new(rows);

    /// <summary>The general rows, each a Fenwick tree.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfFenwickTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>> RowsOfFenwickTrees(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>The general rows, each the dedicated sum Fenwick tree.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfSumFenwickTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>> RowsOfSumFenwickTrees(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>The general rows, each over square-root blocks.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfSqrtBlocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>> RowsOfSqrtBlocks(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>The general rows, each a sum segment tree accumulating point assignments as point additions.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfAccumulatingSumSegmentTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static RowPointAddRangeQueries<int, Addition<int>, PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>>> RowsOfAccumulatingSumSegmentTrees(int[][] rows) =>
        new(rows, row => new(new(row)));

    /// <summary>The scan of the cells.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("Scan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static MatrixScan<int, Addition<int>> Scan(int[][] rows) => new(rows);
}
