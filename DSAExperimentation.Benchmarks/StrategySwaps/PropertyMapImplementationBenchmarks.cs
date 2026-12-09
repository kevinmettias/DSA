using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The property-map experiment (program S; ARCHITECTURE 21.10): a frequency count over seeded keys - each looked up
// and set - through one generic loop over every implementation of IPropertyMap: the library's chained hash map
// (the baseline), the BCL dictionary, open addressing, direct addressing over the keys' dense universe, the sorted
// array and the association list. The sizes start at a handful of keys, where a scan or a shift costs nothing and
// hashing's fixed cost shows, and stop where the association list's O(n) lookup still finishes.
public class PropertyMapImplementationBenchmarks
{
    private const int Seed = 1;

    private int[] _keys = null!;
    private int _distinct;

    [Params(16, 256, 4_096)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _distinct = Math.Max(1, Steps / 2);
        _keys = [.. Enumerable.Range(0, Steps).Select(_ => random.Next(_distinct))];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] ChainedHashMap() => FrequencyRun.Of(new HashMapVertexMap<int, int>(), _keys);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Dictionary() => FrequencyRun.Of(new HashVertexMap<int, int>(), _keys);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] OpenAddressing() => FrequencyRun.Of(new ProbingVertexMap<int, int, StructuralIdentity<int>>(), _keys);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] DirectAddressing() => FrequencyRun.Of(new DenseVertexMap<int, int, DenseRangeVertices>(new DenseRangeVertices(_distinct)), _keys);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SortedArray() => FrequencyRun.Of(new SortedArrayMap<int, int>(), _keys);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Association() => FrequencyRun.Of(new AssociationList<int, int>(), _keys);
}
