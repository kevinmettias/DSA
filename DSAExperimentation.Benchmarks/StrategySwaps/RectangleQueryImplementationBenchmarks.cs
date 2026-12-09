using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The static rectangle experiment (program S; ARCHITECTURE 21.10): every implementation of IRectangleQuery built
// from one matrix and read by RectangleReadings.BlockTotals, one rectangle per cell - the dedicated matrix prefix
// sums (the baseline), the prefix sums composed a row at a time both fixed and through the general rows, the
// two-dimensional Fenwick tree, the Fenwick trees composed a row at a time fixed and through the general rows over
// either tree, and the scan. Preparation is in every row, so the trees' builds stand against the scan's copy; the
// radius sets the rectangles' height, which the row-composed arms pay per row and the scan per cell.
public class RectangleQueryImplementationBenchmarks
{
    private RectangleQueryWorkload _workload = null!;

    [Params(64, 256)]
    public int Side { get; set; }

    [Params(1, 16)]
    public int Radius { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RectangleQueryWorkload.Build(Side);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[][] MatrixPrefix() => RectangleReadings.BlockTotals<MatrixPrefixSums<int, Addition<int>>, int>(new(_workload.Matrix), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowPrefix() => RectangleReadings.BlockTotals<RowPrefixSums<int, Addition<int>>, int>(new(_workload.Matrix), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfPrefixSums() =>
        RectangleReadings.BlockTotals<RowRangeQueries<int, Addition<int>, PrefixSums<int, Addition<int>>>, int>(new(_workload.Matrix, row => new(row)), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] MatrixFenwick() => RectangleReadings.BlockTotals<MatrixFenwickTree<int, Addition<int>>, int>(new(_workload.Matrix), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowFenwick() => RectangleReadings.BlockTotals<RowFenwickTrees<int, Addition<int>>, int>(new(_workload.Matrix), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfFenwickTrees() =>
        RectangleReadings.BlockTotals<RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>>, int>(new(_workload.Matrix, row => new(row)), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfSumFenwickTrees() =>
        RectangleReadings.BlockTotals<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>, int>(new(_workload.Matrix, row => new(row)), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] RowsOfSqrtBlocks() =>
        RectangleReadings.BlockTotals<RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>, int>(new(_workload.Matrix, row => new(row)), Radius);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[][] Scan() => RectangleReadings.BlockTotals<MatrixScan<int, Addition<int>>, int>(new(_workload.Matrix), Radius);
}
