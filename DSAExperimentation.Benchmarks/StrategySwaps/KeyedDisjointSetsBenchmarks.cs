using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The keyed disjoint-sets experiment (program S; ARCHITECTURE 21.10): the disjoint-sets script over word keys run
// through one generic loop over every implementation of IKeyedDisjointSets - the hand composition of the chained
// hash map and DisjointSet (the baseline); the indexed partition over that same pair, so the injection's own cost
// is a row of its own, and over the BCL dictionary with DisjointSet, the forest and quick-find, and over a sorted
// array with the forest, so the map is an axis as the partition is; the forest kept in dictionaries over the keys;
// and the member lists. Each arm builds its structure from the keys, so numbering them is in every row.
public class KeyedDisjointSetsBenchmarks
{
    private KeyedDisjointSetsWorkload _workload = null!;

    [Params(UnionScript.RandomPairs, UnionScript.Chain)]
    public UnionScript Script { get; set; }

    [Params(1_000, 4_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = KeyedDisjointSetsWorkload.Build(Script, Count);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public bool[] Composed() => KeyedDisjointSetsRun.Of(new KeyedDisjointSet<string>(_workload.Keys), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] IndexedChainedDisjointSet() =>
        KeyedDisjointSetsRun.Of(new IndexedDisjointSets<string, HashMapVertexMap<string, int>, DisjointSet>(_workload.Keys, new(), count => new(count)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] IndexedDisjointSet() =>
        KeyedDisjointSetsRun.Of(new IndexedDisjointSets<string, HashVertexMap<string, int>, DisjointSet>(_workload.Keys, new(), count => new(count)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] IndexedForest() =>
        KeyedDisjointSetsRun.Of(new IndexedDisjointSets<string, HashVertexMap<string, int>, UnionFindForest<LinkBySize, PathHalving>>(_workload.Keys, new(), count => new(count)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] IndexedQuickFind() =>
        KeyedDisjointSetsRun.Of(new IndexedDisjointSets<string, HashVertexMap<string, int>, QuickFind>(_workload.Keys, new(), count => new(count)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] IndexedSortedForest() =>
        KeyedDisjointSetsRun.Of(new IndexedDisjointSets<string, SortedArrayMap<string, int>, UnionFindForest<LinkBySize, PathHalving>>(_workload.Keys, new(), count => new(count)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] ParentMap() => KeyedDisjointSetsRun.Of(new ParentMapForest<string>(_workload.Keys), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] MemberLists() => KeyedDisjointSetsRun.Of(new MemberListPartition<string>(_workload.Keys), _workload);
}
