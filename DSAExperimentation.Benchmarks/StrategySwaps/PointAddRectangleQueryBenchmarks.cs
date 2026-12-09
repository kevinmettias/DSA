using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The dynamic rectangle experiment (program S; ARCHITECTURE 21.10): every implementation of IPointAddRectangleQuery
// built from one matrix and run through one seeded script of a cell's delta then a rectangle's total per step - the
// two-dimensional Fenwick tree (the baseline), the Fenwick trees composed a row at a time fixed and through the
// general rows over either tree, and the scan, whose O(1) update stands against its O(area) query.
public class PointAddRectangleQueryBenchmarks
{
    private RectangleQueryWorkload _workload = null!;

    [Params(64, 256)]
    public int Side { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RectangleQueryWorkload.Build(Side);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] MatrixFenwick() => RectangleQueryRun.Of(new MatrixFenwickTree<int, Addition<int>>(_workload.Matrix), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] RowFenwick() => RectangleQueryRun.Of(new RowFenwickTrees<int, Addition<int>>(_workload.Matrix), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] RowsOfFenwickTrees() =>
        RectangleQueryRun.Of(new RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>>(_workload.Matrix, row => new(row)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] RowsOfSumFenwickTrees() =>
        RectangleQueryRun.Of(new RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>(_workload.Matrix, row => new(row)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] RowsOfSqrtBlocks() =>
        RectangleQueryRun.Of(new RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>(_workload.Matrix, row => new(row)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] RowsOfAccumulatingSumSegmentTrees() =>
        RectangleQueryRun.Of(
            new RowPointAddRangeQueries<int, Addition<int>, PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>>>(_workload.Matrix, row => new(new(row))),
            _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Scan() => RectangleQueryRun.Of(new MatrixScan<int, Addition<int>>(_workload.Matrix), _workload);
}
