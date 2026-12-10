using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The common-prefix queries alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// CommonPrefixImplementationBenchmarks' texts and pairs, each implementation built once in setup and only the queries
// timed, so a row reads what answering costs apart from what building cost - the suffix array under a segment tree
// (the baseline), under the bottom-up segment tree and under a sparse table, the rolling hash and the direct
// comparison. The build-and-use class less this one is the build's share.
public class CommonPrefixUseBenchmarks
{
    private CommonPrefixWorkload _workload = null!;
    private LongestCommonPrefixQueries<SegmentTree<int, Minimum<int>>> _overSegmentTree = null!;
    private LongestCommonPrefixQueries<BottomUpSegmentTree<int, Minimum<int>>> _overBottomUpTree = null!;
    private LongestCommonPrefixQueries<SparseTable<int, Minimum<int>>> _overSparseTable = null!;
    private HashedCommonPrefix _hashed = null!;
    private DirectCommonPrefix _direct = null!;

    [Params(TextShape.Random, TextShape.Periodic)]
    public TextShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = CommonPrefixWorkload.Build(Shape, Length);
        var suffixArray = new SuffixArray(_workload.Text);
        _overSegmentTree = new(suffixArray, values => new(values));
        _overBottomUpTree = new(suffixArray, values => new(values));
        _overSparseTable = new(suffixArray, values => new(values));
        _hashed = new(_workload.Text);
        _direct = new(_workload.Text);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] SuffixArrayOverSegmentTree() => CommonPrefixRun.Of(_overSegmentTree, _workload);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SuffixArrayOverBottomUpTree() => CommonPrefixRun.Of(_overBottomUpTree, _workload);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SuffixArrayOverSparseTable() => CommonPrefixRun.Of(_overSparseTable, _workload);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Hashed() => CommonPrefixRun.Of(_hashed, _workload);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Direct() => CommonPrefixRun.Of(_direct, _workload);
}
