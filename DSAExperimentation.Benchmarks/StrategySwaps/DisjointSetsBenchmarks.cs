using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The disjoint-sets experiment (program S; ARCHITECTURE 21.10): one script of unions and queries run over every
// implementation of IDisjointSets through one generic loop - the reachability partition over a growing graph, the
// union-find forest under five policy pairs, the forest in one array with its roots holding their sizes (beside the
// composed pair it fuses, size and full compression, so the row isolates the representation), quick-find and the
// hard-coded DisjointSet - against the same loop written directly over DisjointSet, the baseline, so the contract's
// own dispatch is a row of its own. Each arm
// builds its structure from the element count, so construction is in every row. The chain script is the union
// order that builds a path under naive linking. Quick-find relabels and the reachability partition walks a whole
// component on every find, so both grow quadratically; the sizes stay where they finish.
public class DisjointSetsBenchmarks
{
    private DisjointSetsWorkload _workload = null!;

    [Params(UnionScript.RandomPairs, UnionScript.Chain)]
    public UnionScript Script { get; set; }

    [Params(1_000, 4_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = DisjointSetsWorkload.Build(Script, Count);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public bool[] DirectOverDisjointSet() => DisjointSetsRun.Direct(new DisjointSet(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ThroughTheContract() => DisjointSetsRun.Of(new DisjointSet(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ForestByRankFullyCompressed() => DisjointSetsRun.Of(new UnionFindForest<LinkByRank, FullCompression>(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ForestBySizeHalved() => DisjointSetsRun.Of(new UnionFindForest<LinkBySize, PathHalving>(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ForestBySizeFullyCompressed() => DisjointSetsRun.Of(new UnionFindForest<LinkBySize, FullCompression>(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] SignedSizes() => DisjointSetsRun.Of(new SignedSizeForest(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ForestByRankUncompressed() => DisjointSetsRun.Of(new UnionFindForest<LinkByRank, NoCompression>(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ForestNaiveUncompressed() => DisjointSetsRun.Of(new UnionFindForest<LinkNaively, NoCompression>(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] QuickFindLabels() => DisjointSetsRun.Of(new QuickFind(_workload.Count), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] Reachability() => DisjointSetsRun.Of(new ReachabilityPartition(_workload.Count), _workload);
}
