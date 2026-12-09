using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The point-add experiment (program S; ARCHITECTURE 21.10): every implementation of IPointAddRangeQuery under
// addition run through one seeded script of a point addition then a range sum per position - the Fenwick tree (the
// baseline), the dedicated sum Fenwick tree, the segment tree, the dedicated sum segment tree and the bottom-up tree
// each made to accumulate, the square-root blocks, and the plain array. Construction is in every row.
public class PointAddImplementationBenchmarks
{
    private PointAddWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PointAddWorkload.Build(Length);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] Fenwick() => PointAddRun.Of(new FenwickTree<int, Addition<int>>(_workload.Values), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SumFenwick() => PointAddRun.Of(new SumFenwickTree<int>(_workload.Values), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] AccumulatingSegmentTree() =>
        PointAddRun.Of(new PointAssignAsPointAdd<int, Addition<int>, SegmentTree<int, Addition<int>>>(new(_workload.Values)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] AccumulatingSumSegmentTree() =>
        PointAddRun.Of(new PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>>(new(_workload.Values)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] AccumulatingBottomUp() =>
        PointAddRun.Of(new PointAssignAsPointAdd<int, Addition<int>, BottomUpSegmentTree<int, Addition<int>>>(new(_workload.Values)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SqrtBlocks() => PointAddRun.Of(new SqrtBlocks<int, Addition<int>>(_workload.Values), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] PlainArray() => PointAddRun.Of(new PointAddArray<int, Addition<int>>(_workload.Values), _workload);
}
