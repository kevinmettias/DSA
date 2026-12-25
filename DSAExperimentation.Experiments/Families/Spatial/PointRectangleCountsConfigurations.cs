using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.DataStructures.Capabilities.Spatial;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Spatial;

namespace DSAExperimentation.Experiments.Families.Spatial;

// The point-in-rectangle counters (program S; phase 5): the k-d tree, the grid buckets, counts in the two-dimensional
// Fenwick tree, in fixed row Fenwick trees, in general rows over sum Fenwick trees and square-root blocks, in the scan,
// and the point list, each running PointRectangleCountsContractTests.
/// <summary>The point-rectangle count family's configurations.</summary>
[Family(typeof(IPointRectangleCounts), LawSuite = "PointRectangleCountsContractTests", Benchmark = "SpatialCountImplementationBenchmarks", SecondBenchmark = "SpatialCountUseBenchmarks", Preparation = "Filled")]
public static class PointRectangleCountsConfigurations
{
    /// <summary>The k-d tree.</summary>
    /// <returns>An empty counter.</returns>
    [Configuration("KdTree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PointKdTree KdTree() => new();

    /// <summary>The grid buckets, in cells of the given side.</summary>
    /// <param name="cellSide">The side of each grid cell.</param>
    /// <returns>An empty counter.</returns>
    [Configuration("Buckets", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GridBuckets Buckets(int cellSide) => new(cellSide);

    /// <summary>Counts in the two-dimensional Fenwick tree.</summary>
    /// <param name="side">The grid's side length.</param>
    /// <returns>An empty counter.</returns>
    [Configuration("CountsInMatrixFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GridCounts<MatrixFenwickTree<int, Addition<int>>> CountsInMatrixFenwick(int side) =>
        new(side, side, rows => new(rows));

    /// <summary>Counts in the fixed row Fenwick trees.</summary>
    /// <param name="side">The grid's side length.</param>
    /// <returns>An empty counter.</returns>
    [Configuration("CountsInRowFenwick", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GridCounts<RowFenwickTrees<int, Addition<int>>> CountsInRowFenwick(int side) =>
        new(side, side, rows => new(rows));

    /// <summary>Counts in the general rows over dedicated sum Fenwick trees.</summary>
    /// <param name="side">The grid's side length.</param>
    /// <returns>An empty counter.</returns>
    [Configuration("CountsInSumFenwickRows", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GridCounts<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>> CountsInSumFenwickRows(int side) =>
        new(side, side, rows => new(rows, row => new(row)));

    /// <summary>Counts in the general rows over square-root blocks.</summary>
    /// <param name="side">The grid's side length.</param>
    /// <returns>An empty counter.</returns>
    [Configuration("CountsInSqrtBlockRows", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GridCounts<RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>> CountsInSqrtBlockRows(int side) =>
        new(side, side, rows => new(rows, row => new(row)));

    /// <summary>Counts in the scan of cells.</summary>
    /// <param name="side">The grid's side length.</param>
    /// <returns>An empty counter.</returns>
    [Configuration("CountsInScan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static GridCounts<MatrixScan<int, Addition<int>>> CountsInScan(int side) =>
        new(side, side, rows => new(rows));

    /// <summary>The list of points.</summary>
    /// <returns>An empty counter.</returns>
    [Configuration("Listed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PointList Listed() => new();
}
