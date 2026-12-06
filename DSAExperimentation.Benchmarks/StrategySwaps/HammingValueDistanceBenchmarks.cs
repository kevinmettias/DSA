using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One word chain's one target searched through the two witnesses: the reference HammingNode per string,
// whose visited set is a set of nodes, and the value representation's strings over HammingVertices,
// whose visited set is a bool array keyed by the string's own rank. Both arms are handed the graph, its
// values and the target built in setup, so the row is the two witnesses' cost and nothing else. The
// target is the chain's last word, which the graph's extra pairwise edges may reach before the whole
// component is explored.
public class HammingValueDistanceBenchmarks
{
    private const int WordLength = 6;
    private const int RandomSeed = 127;

    private HammingGraph _graph = null!;

    private HammingNode _target = null!;

    private HammingSuccessors _successors;

    private HammingVertices _vertices;

    private string _rootValue = "";

    private string _targetValue = "";

    [Params(200, 2_000)]
    public int WordCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var (words, first, last) =
            HammingWorkloads.BuildChain<EnglishLowercase>(WordCount, WordLength, seed: RandomSeed);

        _graph = HammingGraph.Build(first, words, ProcessIndependentStringComparer.Instance);
        _graph.TryGetNode(last, out _target);

        var values = HammingValues.Build(_graph, words);
        _successors = new HammingSuccessors(HammingValueGraph.Build(_graph, values));
        _vertices = new HammingVertices(values);
        _rootValue = first;
        _targetValue = last;
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int? ReferenceNode() => HammingDistances.To(_graph.Root, _target);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int? ValueVertex() => HammingValueDistances.To(_successors, _vertices, _rootValue, _targetValue);
}
