using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.SubstringIndexes;

// The substring-index laws (ICountingSubstringIndex; program S): presence and occurrence counts agree with a direct
// scan of the text, overlapping occurrences included, the empty pattern is present at every insertion point and absent
// patterns count zero. Each concrete index is generated from its declaration in SubstringIndexConfigurations (phase 5).
public abstract class SubstringIndexContractTests
{
    private const int Seed = 2026;
    private const int Texts = 30;
    private const int LongestText = 32;
    private const int PatternsPerText = 6;
    private const int LongestPattern = 6;

    private const string Alphabet = "abc";

    [Fact]
    public void HasSubstring_SeededTextsAndPatterns_AgreeWithADirectScan()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Texts; trial++)
        {
            var (text, index) = RandomIndex(random);

            for (var probe = 0; probe < PatternsPerText; probe++)
            {
                var pattern = PatternOf(random, text);

                Assert.Equal(Occurrences(text, pattern) > 0, index.HasSubstring(pattern));
            }
        }
    }

    [Fact]
    public void CountOccurrences_SeededTextsAndPatterns_AgreeWithADirectScan()
    {
        var random = new Random(Seed + 1);

        for (var trial = 0; trial < Texts; trial++)
        {
            var (text, index) = RandomIndex(random);

            for (var probe = 0; probe < PatternsPerText; probe++)
            {
                var pattern = PatternOf(random, text);

                Assert.Equal(Occurrences(text, pattern), index.CountOccurrences(pattern));
            }
        }
    }

    [Fact]
    public void EmptyPattern_OccursAtEveryInsertionPoint()
    {
        var text = "abracadabra";
        var index = Create(text);

        Assert.True(index.HasSubstring(string.Empty));
        Assert.Equal(text.Length + 1, index.CountOccurrences(string.Empty));
    }

    [Fact]
    public void AbsentPattern_HasNoSubstringAndZeroOccurrences()
    {
        var index = Create("abracadabra");

        Assert.Equal((false, 0), (index.HasSubstring("xyz"), index.CountOccurrences("xyz")));
    }

    // The implementation under test over a text.
    protected abstract ICountingSubstringIndex Create(string text);

    // A seeded text and its index built from that same text.
    private (string Text, ICountingSubstringIndex Index) RandomIndex(Random random)
    {
        var text = Word(random, random.Next(1, LongestText + 1));

        return (text, Create(text));
    }

    private static string PatternOf(Random random, string text)
    {
        if (random.Next(2) == 0)
        {
            var length = random.Next(1, Math.Min(LongestPattern, text.Length) + 1);
            var start = random.Next(text.Length - length + 1);

            return text.Substring(start, length);
        }

        return Word(random, random.Next(1, LongestPattern + 1));
    }

    private static string Word(Random random, int length) =>
        new([.. Enumerable.Range(0, length).Select(_ => Alphabet[random.Next(Alphabet.Length)])]);

    private static int Occurrences(string text, string pattern) =>
        pattern.Length > text.Length
            ? 0
            : Enumerable.Range(0, text.Length - pattern.Length + 1)
                .Count(start => text.AsSpan(start, pattern.Length).SequenceEqual(pattern));
}
