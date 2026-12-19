using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;
using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One word chain's one target searched through the two witnesses: the reference HammingNode per string,
// whose visited set is a set of nodes, and the value representation's strings over HammingVertices,
// whose visited set is a bool array keyed by the string's own rank. Both arms are handed the graph, its
// values and the target built in setup, so the row is the two witnesses' cost and nothing else. The
// target is the chain's last word, which the graph's extra pairwise edges may reach before the whole
// component is explored.
// Its arms are generated from HammingValueDistanceConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the search strategy, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(HammingValueDistanceConfigurations))]
public partial class HammingValueDistanceBenchmarks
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

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int? Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, HammingValueDistanceConfigurations.IHammingValueDistanceStrategy<TStrategy> =>
        TStrategy.Distance(configuration, _graph, _target, _successors, _vertices, _rootValue, _targetValue);
}
