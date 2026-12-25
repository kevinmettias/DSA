using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.LeetCode.Solutions.ConcatenatedWords;
using DSAExperimentation.DataStructures.Associative;
using WordTrie = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.Trie<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
        DSAExperimentation.Domain.Language.English.EnglishLowercase,
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.DenseTrieLayout,
        bool>,
    bool>;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are ConcatenatedWordsSolution's, the same methods
// ConcatenatedWordsSolutionTests proves correct. _words tiles a single short dictionary
// word into one long candidate plus the dictionary word itself, so both
// strategies reach the identical classification, isolating the segmentation-scan
// cost. Each arm is handed the prepared lookup structure its hoisted overload
// takes - a Set for the DP scan, a Trie for the pruned walk - so dictionary
// construction is charged to [GlobalSetup] rather than to the scan being
// measured. LC 472 caps a word at 30 letters, so the tiled candidate stops at 30.
public class ConcatenatedWordsBenchmarks
{
    private const string DictionaryWord = "cat";
    private const int DictionaryWordLength = 3;

    private string[] _words = [];

    private Set<string> _dictionary = new();
    private WordTrie _trie = new();
    [Params(6, 30)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var tiles = Enumerable.Repeat(DictionaryWord, Length / DictionaryWordLength);
        var candidate = string.Concat(tiles);
        _words = [candidate, DictionaryWord];

        _dictionary = new Set<string>(_words, ProcessIndependentStringComparer.Instance);

        _trie = new WordTrie();
        foreach (var word in _words)
        {
            _trie.Set(word, true);
        }
    }

    [Benchmark(Baseline = true)]
    public List<string> HashSetUnboundedScan() =>
        ConcatenatedWordsSolution.FindAllByHashSetScan(_words, _dictionary);

    [Benchmark]
    public List<string> TriePrunedMemoized() =>
        ConcatenatedWordsSolution.FindAllByTriePrunedMemo(_words, _trie);
}
