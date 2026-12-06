using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.LeetCode.Solutions.PrintWordsVertically;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are PrintWordsVerticallySolution's, the same methods
// PrintWordsVerticallySolutionTests proves correct - a List<char> column materialized as a
// padded string and TrimEnd'ed (baseline) against this repo's own
// DynamicArray<char> trimmed in place by popping its tail. Unlike the pre-refactor
// version, which only accumulated each row's length so no output list had to be
// built, both arms now return LeetCode's actual answer, the rows themselves; the
// rows were being built either way, so the comparison is still about the trimming.
//
// Each arm is handed the prepared word list its hoisted overload takes, so the
// sentence split is charged to [GlobalSetup] rather than to the measured method.
//
// WordCount stops at 27: this seed's first 27 words, joined by single spaces, make a
// 195-character sentence, the most of them that fits LC 1324's 200-character cap.
public class PrintWordsVerticallyBenchmarks
{
    private const int RandomSeed = 1324; // LC problem number
    private const int WordLengthUpperBound = 12; // exclusive upper bound passed to Random.Next

    private DynamicArray<string> _words = new();

    [Params(5, 27)]
    public int WordCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        _words = new DynamicArray<string>();

        for (var i = 0; i < WordCount; i++)
        {
            _words.Add(RandomWord(random));
        }
    }

    private static string RandomWord(Random random)
    {
        var wordLength = random.Next(1, WordLengthUpperBound);
        return new([.. Enumerable.Range(0, wordLength).Select(_ => (char)('A' + random.Next(EnglishLetters.Size)))]);
    }

    [Benchmark(Baseline = true)]
    public List<string> ListCharTrimEnd() =>
        PrintWordsVerticallySolution.PrintVerticallyByListTrimEnd(_words);

    [Benchmark]
    public List<string> DynamicArrayTrimTail() =>
        PrintWordsVerticallySolution.PrintVerticallyByDynamicArrayColumns(_words);
}
