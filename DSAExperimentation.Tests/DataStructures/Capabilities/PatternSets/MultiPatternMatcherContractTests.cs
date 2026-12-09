using DSAExperimentation.DataStructures.Capabilities.PatternSets;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PatternSets;

// The multi-pattern laws (IMultiPatternMatcher; program S), held by every implementation - the automaton, one search
// per pattern under three searches, the length buckets and the naive comparison - over seeded two-letter texts and
// pattern sets, every occurrence against a direct comparison: each occurrence once, by start and then by pattern
// index, overlapping occurrences all reported, and a pattern given twice reported for both of its places.
public abstract class MultiPatternMatcherContractTests<TMatcher>
    where TMatcher : IMultiPatternMatcher
{
    private const int Seed = 1065;
    private const int Trials = 40;
    private const int TextLength = 30;
    private const int MostPatterns = 6;
    private const int LongestPattern = 4;
    private const string Letters = "ab";

    private static readonly string[] Repeated = ["ab", "b", "ab"];
    private static readonly PatternMatch[] RepeatedMatches = [new(0, 0), new(0, 2), new(1, 1), new(2, 0), new(2, 2), new(3, 1)];
    private static readonly PatternMatch[] OverlappingMatches = [new(0, 0), new(1, 0)];

    [Fact]
    public void FindAll_SeededTextsAndPatterns_IsEveryOccurrenceInOrder()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            var text = Word(random, TextLength);
            string[] patterns = [.. Enumerable.Range(0, random.Next(1, MostPatterns + 1)).Select(_ => Word(random, random.Next(1, LongestPattern + 1)))];

            Assert.Equal(DirectMatches(text, patterns), Create(patterns).FindAll(text));
        }
    }

    [Fact]
    public void FindAll_APatternGivenTwice_IsReportedForBoth() => Assert.Equal(RepeatedMatches, Create(Repeated).FindAll("abab"));

    [Fact]
    public void FindAll_OverlappingOccurrences_AreAllReported() => Assert.Equal(OverlappingMatches, Create(["aaa"]).FindAll("aaaa"));

    [Fact]
    public void FindAll_AnEmptyText_IsNoOccurrence() => Assert.Empty(Create(Repeated).FindAll(string.Empty));

    [Fact]
    public void PatternCount_IsThePatternsGiven() => Assert.Equal(Repeated.Length, Create(Repeated).PatternCount);

    [Fact]
    public void PatternLength_IsEachPatternsLength() => Assert.Equal([2, 1, 2], Enumerable.Range(0, Repeated.Length).Select(Create(Repeated).PatternLength));

    // The implementation under test, prepared from patterns.
    protected abstract TMatcher Create(IEnumerable<string> patterns);

    private static string Word(Random random, int length) => new([.. Enumerable.Range(0, length).Select(_ => Letters[random.Next(Letters.Length)])]);

    private static List<PatternMatch> DirectMatches(string text, string[] patterns) =>
        [.. Enumerable.Range(0, text.Length).SelectMany(start => Enumerable.Range(0, patterns.Length).Where(index => text.AsSpan(start).StartsWith(patterns[index])).Select(index => new PatternMatch(start, index)))];
}
