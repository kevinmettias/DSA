using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.LeetCode.Solutions.WordLadder;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are WordLadderSolution's, the same methods
// WordLadderSolutionTests proves correct. The word set is a connected mutation chain, so
// endWord is always genuinely reachable and both strategies run a full BFS instead
// of failing fast. Each arm gets the prepared input its hoisted overload takes, so
// dictionary/graph construction is charged to [GlobalSetup].
public class WordLadderBenchmarks
{
    private const int WordLength = 6;
    private const int RandomSeed = 127; private Set<string> _wordSet = new();

    private HammingGraph _graph = null!;
    private string _beginWord = "";
    private string _endWord = "";
    // LC problem number

    [Params(200, 2_000)]
    public int WordCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var (words, beginWord, endWord) =
            HammingWorkloads.BuildChain<EnglishLowercase>(WordCount, WordLength, seed: RandomSeed);

        _beginWord = beginWord;
        _endWord = endWord;
        _wordSet = new Set<string>(words, ProcessIndependentStringComparer.Instance);
        _graph = HammingGraph.Build(beginWord, words, ProcessIndependentStringComparer.Instance);
    }

    [Benchmark(Baseline = true)]
    public int MutationQueueBfs() =>
        WordLadderSolution.LadderLengthByMutationQueue(
            new BeginWord(_beginWord), new EndWord(_endWord), _wordSet);

    [Benchmark]
    public int ReduceGraphBfs() => WordLadderSolution.LadderLengthByReduceGraph(_graph, _endWord);
}
