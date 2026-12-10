using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The common-prefix experiment (program S; ARCHITECTURE 21.10): every implementation of ICommonPrefixQueries built
// from one text and asked as many pairs as the text has characters, through one generic loop - the suffix array
// under a segment tree (the baseline), under the bottom-up segment tree and under a sparse table, the rolling hash
// searched by length, and the direct comparison. The bottom-up tree keeps the baseline's O(log n) query and drops its
// recursion, so it separates the sparse table's O(1) query from leaving the recursive tree (the review of 2026-12-09,
// its intermediate rungs). Preparation is in every row, so the suffix array's O(n log n) build stands against the direct
// comparison's none; the periodic text is where the direct comparison's long scans show.
public class CommonPrefixImplementationBenchmarks
{
    private CommonPrefixWorkload _workload = null!;

    [Params(TextShape.Random, TextShape.Periodic)]
    public TextShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = CommonPrefixWorkload.Build(Shape, Length);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] SuffixArrayOverSegmentTree() =>
        CommonPrefixRun.Of(new LongestCommonPrefixQueries<SegmentTree<int, Minimum<int>>>(new SuffixArray(_workload.Text), values => new(values)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SuffixArrayOverBottomUpTree() =>
        CommonPrefixRun.Of(
            new LongestCommonPrefixQueries<BottomUpSegmentTree<int, Minimum<int>>>(new SuffixArray(_workload.Text), values => new(values)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SuffixArrayOverSparseTable() => CommonPrefixRun.Of(new LongestCommonPrefixQueries<SparseTable<int, Minimum<int>>>(new SuffixArray(_workload.Text), values => new(values)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Hashed() => CommonPrefixRun.Of(new HashedCommonPrefix(_workload.Text), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Direct() => CommonPrefixRun.Of(new DirectCommonPrefix(_workload.Text), _workload);
}
