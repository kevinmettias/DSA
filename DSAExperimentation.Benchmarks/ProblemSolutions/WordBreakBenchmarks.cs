using DSAExperimentation.LeetCode.Solutions.WordBreak;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: all arms are WordBreakSolution's, the same methods
// CatalogCaseTests proves correct. _source tiles a single short dictionary word, so the
// scan has to walk the whole string confirming segmentability rather than
// bailing out early on a dead prefix. Length stops at LC 139's 300 letters.
public class WordBreakBenchmarks
{
    private const string RepeatedWord = "cat";

    private static readonly string[] Dictionary = [RepeatedWord];

    private string _source = "";

    [Params(30, 300)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var repeatedWords = Enumerable.Repeat(RepeatedWord, Length / RepeatedWord.Length);
        _source = string.Concat(repeatedWords);
    }

    [Benchmark]
    public bool CanBreakByTrieMemoized() =>
        WordBreakSolution.CanBreakByTrieMemoized(_source, Dictionary);

    [Benchmark(Baseline = true)]
    public bool IterativeReachability() =>
        WordBreakSolution.CanBreakByIterativeReachability(_source, Dictionary);

    [Benchmark]
    public bool LineWalk() => WordBreakSolution.CanBreakByLineWalk(_source, Dictionary);
}
