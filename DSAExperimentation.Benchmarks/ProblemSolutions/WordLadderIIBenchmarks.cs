using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.LeetCode.Solutions.WordLadderII;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are WordLadderIISolution's. Unlike the pre-refactor
// version, which counted sequences rather than building them so the two arms could
// skip materializing a potentially exponential result, both arms now return
// LeetCode's actual answer - the same methods WordLadderIISolutionTests proves correct.
// On a chain-shaped workload the shortest-path DAG is narrow, so building the
// sequences costs little and the comparison is still about search cost. Words are
// LC 126's longest, 5 letters.
public class WordLadderIIBenchmarks
{
    private const int WordLength = 5;
    private const int RandomSeed = 126; private Set<string> _wordSet = new();

    private HammingGraph _graph = null!;
    private string _beginWord = "";
    private string _endWord = "";
    // LC problem number

    [Params(50, 300)]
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
    public List<string[]> MutationLayeredBfsBacktrack() =>
        WordLadderIISolution.FindLaddersByLayeredMutation(
            new WordLadderIISolution.BeginWord(_beginWord),
            new WordLadderIISolution.EndWord(_endWord),
            _wordSet);

    [Benchmark]
    public List<string[]> ReduceGraphBfsBacktrack() =>
        WordLadderIISolution.FindLaddersByReduceGraph(
            _graph, new WordLadderIISolution.EndWord(_endWord));
}
