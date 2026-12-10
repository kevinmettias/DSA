using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The rectangle totals alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// RectangleQueryImplementationBenchmarks' matrix and radii, each implementation built once in setup and only the block
// totals timed, so a row reads what a rectangle query costs apart from what building cost - the matrix prefix sums (the
// baseline), the row prefix sums, rows of prefix sums, the matrix Fenwick tree, rows of Fenwick trees, of dedicated sum
// Fenwick trees and of square-root blocks, and the scan. The build-and-use class less this one is the build's share,
// the share the record's "the two-dimensional Fenwick tree pays O(n log^2 n) to build" turns on.
public class RectangleQueryUseBenchmarks
{
    private RectangleQueryWorkload _workload = null!;
    private MatrixPrefixSums<int, Addition<int>> _matrixPrefix = null!;
    private RowPrefixSums<int, Addition<int>> _rowPrefix = null!;
    private RowRangeQueries<int, Addition<int>, PrefixSums<int, Addition<int>>> _rowsOfPrefixSums = null!;
    private MatrixFenwickTree<int, Addition<int>> _matrixFenwick = null!;
    private RowFenwickTrees<int, Addition<int>> _rowFenwick = null!;
    private RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>> _rowsOfFenwickTrees = null!;
    private RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>> _rowsOfSumFenwickTrees = null!;
    private RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>> _rowsOfSqrtBlocks = null!;
    private MatrixScan<int, Addition<int>> _scan = null!;

    [Params(64, 256)]
    public int Side { get; set; }

    [Params(1, 16)]
    public int Radius { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = RectangleQueryWorkload.Build(Side);
        var matrix = _workload.Matrix;
        _matrixPrefix = new(matrix);
        _rowPrefix = new(matrix);
        _rowsOfPrefixSums = new(matrix, row => new(row));
        _matrixFenwick = new(matrix);
        _rowFenwick = new(matrix);
        _rowsOfFenwickTrees = new(matrix, row => new(row));
        _rowsOfSumFenwickTrees = new(matrix, row => new(row));
        _rowsOfSqrtBlocks = new(matrix, row => new(row));
        _scan = new(matrix);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[][] MatrixPrefix() => RectangleReadings.BlockTotals<MatrixPrefixSums<int, Addition<int>>, int>(_matrixPrefix, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowPrefix() => RectangleReadings.BlockTotals<RowPrefixSums<int, Addition<int>>, int>(_rowPrefix, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfPrefixSums() =>
        RectangleReadings.BlockTotals<RowRangeQueries<int, Addition<int>, PrefixSums<int, Addition<int>>>, int>(_rowsOfPrefixSums, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] MatrixFenwick() => RectangleReadings.BlockTotals<MatrixFenwickTree<int, Addition<int>>, int>(_matrixFenwick, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowFenwick() => RectangleReadings.BlockTotals<RowFenwickTrees<int, Addition<int>>, int>(_rowFenwick, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfFenwickTrees() =>
        RectangleReadings.BlockTotals<RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>>, int>(_rowsOfFenwickTrees, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfSumFenwickTrees() =>
        RectangleReadings.BlockTotals<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>, int>(_rowsOfSumFenwickTrees, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfSqrtBlocks() =>
        RectangleReadings.BlockTotals<RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>, int>(_rowsOfSqrtBlocks, Radius);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] Scan() => RectangleReadings.BlockTotals<MatrixScan<int, Addition<int>>, int>(_scan, Radius);
}
