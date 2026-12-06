using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One word chain's start-to-last search, with no graph built at all, through the two mutation searches:
// HammingSearch's BCL queue and visited set over mutations generated on the fly, and the value arm's
// dense universe over the allowed words plus the start, whose guard is a bool array keyed by a word's
// own rank. Both arms generate the same one-character mutations and filter them by the same allowed
// set, so the row is the search's cost. The universe, the set and the endpoints are built in setup.
public class HammingMutationSearchBenchmarks
{
    private const int WordLength = 6;
    private const int RandomSeed = 127;

    private Set<string> _allowed = new();

    private MutationStart _start;

    private MutationTarget _target;

    private HammingMutationSuccessors<EnglishLowercase> _successors;

    private HammingVertices _vertices;

    [Params(200, 2_000)]
    public int WordCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var (words, first, last) =
            HammingWorkloads.BuildChain<EnglishLowercase>(WordCount, WordLength, seed: RandomSeed);

        _allowed = new Set<string>(words, ProcessIndependentStringComparer.Instance);
        _start = new MutationStart(first);
        _target = new MutationTarget(last);
        _successors = new HammingMutationSuccessors<EnglishLowercase>(_allowed);
        _vertices = new HammingVertices(HammingValues.Build([first, .. words]));
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int? ReferenceSearch() => HammingSearch.MutationDistance<EnglishLowercase>(_start, _target, _allowed);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int? ValueVertex() => HammingValueDistances.MutationDistance(_successors, _vertices, _start, _target);
}
