using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;
using DSAExperimentation.Domain.Language.English;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The prefix-map experiment (program S; ARCHITECTURE 21.10): one workload of stored words and probes over every
// implementation of IPrefixMap through one generic loop - the trie under the dense slot store (the baseline), the
// packed slot store and the hashed store; the edge-map trie, a general labelled graph's storage holding a tree;
// the sorted array, no tree at all; and the prefix closure, every prefix hashed. Each arm builds its map from
// empty, so insertion is in every row; the sorted array's insertion shifts later keys, which bounds the sizes.
public class PrefixMapImplementationBenchmarks
{
    private PrefixWorkload _workload = null!;

    [Params(1_000, 10_000)]
    public int Words { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PrefixWorkload.Build(Words);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] TrieOverDenseSlots() => PrefixRuns.Of(new Trie<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>(), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TrieOverPackedSlots() => PrefixRuns.Of(new Trie<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>, int>(), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TrieOverHashedChildren() => PrefixRuns.Of(new Trie<HashedChildren<int>, int>(), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] EdgeMap() => PrefixRuns.Of(new EdgeMapTrie<int>(), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SortedArray() => PrefixRuns.Of(new SortedPrefixMap<int>(), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] PrefixClosure() => PrefixRuns.Of(new PrefixClosureMap<int>(), _workload);
}
