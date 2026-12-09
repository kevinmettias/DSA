using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range-add experiment (program S; ARCHITECTURE 21.10): every implementation of IRangeAddRangeQuery run through
// one seeded script of a range addition then a range sum per position - the range Fenwick tree over its product
// group (the baseline), the lazy segment tree, the difference trees over the general and the dedicated point-add
// Fenwick tree, the dedicated sum range tree, and the plain array, whose O(length) operations stand against the
// trees' O(log n). Construction is in every row.
public class RangeAddImplementationBenchmarks
{
    private RangeAddWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RangeAddWorkload.Build(Length);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public long[] RangeFenwick() => RangeAddRun.Of(new RangeFenwickTree<long, Addition<long>>(_workload.Length), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long[] LazySegment() => RangeAddRun.Of(new LazySumSegmentTree<long>(_workload.Length), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long[] DifferencesInFenwickTrees() =>
        RangeAddRun.Of(new DifferenceTrees<long, FenwickTree<long, Addition<long>>>(_workload.Length, length => new(length)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long[] DifferencesInSumFenwickTrees() =>
        RangeAddRun.Of(new DifferenceTrees<long, SumFenwickTree<long>>(_workload.Length, length => new(length)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long[] DifferencesInSqrtBlocks() =>
        RangeAddRun.Of(new DifferenceTrees<long, SqrtBlocks<long, Addition<long>>>(_workload.Length, length => new(new long[length])), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long[] SumRangeFenwick() => RangeAddRun.Of(new SumRangeFenwickTree<long>(_workload.Length), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long[] PlainArray() => RangeAddRun.Of(new RangeAddArray<long>(_workload.Length), _workload);
}
