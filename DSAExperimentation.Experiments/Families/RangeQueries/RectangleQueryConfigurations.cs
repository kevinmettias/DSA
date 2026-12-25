using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Experiments.Families.RangeQueries;

// The rectangle query structures (program S; phase 5): the static prefix-sum families of three configurations and
// the point-add dynamic families of six - row-composed, general rows over Fenwick trees and square-root blocks, the
// two-dimensional Fenwick tree and the scan - each running its refined law suite and the rectangle benchmark.
/// <summary>The rectangle query family's configurations.</summary>
[Family(typeof(IRectangleQuery<int>), LawSuite = "RectangleQueryContractTests", Benchmark = "RectangleQueryImplementationBenchmarks", SecondBenchmark = "RectangleQueryUseBenchmarks")]
public static class RectangleQueryConfigurations
{
    /// <summary>The dedicated two-dimensional prefix sums.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("MatrixPrefix", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static MatrixPrefixSums<int, Addition<int>> MatrixPrefix(int[][] rows) => new(rows);

    /// <summary>One prefix-sum array per row.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowPrefix", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RowPrefixSums<int, Addition<int>> RowPrefix(int[][] rows) => new(rows);

    /// <summary>The general rows, each a prefix-sum array.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfPrefixSums", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RowRangeQueries<int, Addition<int>, PrefixSums<int, Addition<int>>> RowsOfPrefixSums(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>One Fenwick tree per row.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuite = "PointAddRectangleQueryContractTests",
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RowFenwickTrees<int, Addition<int>> RowFenwick(int[][] rows) => new(rows);

    /// <summary>The general rows, each a Fenwick tree over the addition group.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfFenwickTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuite = "PointAddRectangleQueryContractTests",
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>> RowsOfFenwickTrees(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>The general rows, each the dedicated sum Fenwick tree.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfSumFenwickTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuite = "PointAddRectangleQueryContractTests",
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>> RowsOfSumFenwickTrees(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>The general rows, each over square-root blocks.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfSqrtBlocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuite = "PointAddRectangleQueryContractTests",
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>> RowsOfSqrtBlocks(int[][] rows) =>
        new(rows, row => new(row));

    /// <summary>The general rows, each a sum segment tree accumulating point assignments as point additions.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("RowsOfAccumulatingSumSegmentTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuite = "PointAddRectangleQueryContractTests")]
    public static RowPointAddRangeQueries<int, Addition<int>, PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>>> RowsOfAccumulatingSumSegmentTrees(int[][] rows) =>
        new(rows, row => new(new(row)));

    /// <summary>The two-dimensional Fenwick tree.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("MatrixFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuite = "PointAddRectangleQueryContractTests",
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static MatrixFenwickTree<int, Addition<int>> MatrixFenwick(int[][] rows) => new(rows);

    /// <summary>The scan of the cells.</summary>
    /// <param name="rows">The matrix rows.</param>
    /// <returns>A query structure over the matrix.</returns>
    [Configuration("Scan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true, LawSuite = "PointAddRectangleQueryContractTests",
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static MatrixScan<int, Addition<int>> Scan(int[][] rows) => new(rows);
}
