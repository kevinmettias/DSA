using DSAExperimentation.Algorithms.Sequences.StringMatching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// The review's prefix-and-suffix indexing family, its string routines cross-checked on seeded texts:
// the prefix-function and rolling-hash searches must report exactly the starts where the brute force
// finds the pattern (the rolling hash is a screen over an equality brute force, and a collision at
// these sizes is the ~1e-18 event its own note prices), the Z-function must equal the longest common
// prefix of the text with each suffix, the Manacher radii must equal the outward counts, and the
// longest palindromic substring must be the leftmost longest one. None of the references share code
// with the routine it checks.
public sealed partial class StringMatchingCrossCheckTests
{
    private const int TrialCount = 100;

    [Fact]
    public void PrefixFunctionSearch_FindsTheBruteForceStarts()
    {
        var random = new Random(123123);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var (text, pattern) = RandomQuestion(random);

            Assert.Equal(BruteFindAll(text, pattern), PrefixFunctionSearch.FindAll(text, pattern));
        }
    }

    [Fact]
    public void RollingHashSearch_FindsTheBruteForceStarts()
    {
        var random = new Random(234234);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var (text, pattern) = RandomQuestion(random);

            Assert.Equal(BruteFindAll(text, pattern), RollingHashSearch.FindAll(text, pattern));
        }
    }

    [Fact]
    public void ZFunction_MatchesTheLongestCommonPrefixOfEachSuffix()
    {
        var random = new Random(345345);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var text = RandomText(random);

            Assert.Equal(BruteZ(text), ZFunction.Compute(text));
        }
    }

    [Fact]
    public void ManacherRadii_MatchTheOutwardCounts()
    {
        var random = new Random(456456);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var text = RandomText(random);

            Assert.Equal(BruteOddRadii(text), Manacher.ComputeOddRadii(text));
            Assert.Equal(BruteEvenRadii(text), Manacher.ComputeEvenRadii(text));
        }
    }

    [Fact]
    public void LongestPalindromicSubstring_IsTheLeftmostLongest()
    {
        var random = new Random(567567);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var text = RandomText(random);

            Assert.Equal(BruteLongestPalindrome(text), Manacher.FindLongestPalindromicSubstring(text));
        }
    }

    private static (string Text, string Pattern) RandomQuestion(Random random)
    {
        var text = RandomText(random);
        var pattern = new string([.. Enumerable.Range(0, random.Next(1, 7)).Select(_ => (char)('a' + random.Next(3)))]);

        return (text, pattern);
    }

    private static string RandomText(Random random) =>
        new([.. Enumerable.Range(0, random.Next(0, 41)).Select(_ => (char)('a' + random.Next(3)))]);

    private static List<int> BruteFindAll(string text, string pattern)
    {
        var starts = new List<int>();

        for (var start = 0; start + pattern.Length <= text.Length; start++)
        {
            if (text.AsSpan(start, pattern.Length).SequenceEqual(pattern))
            {
                starts.Add(start);
            }
        }

        return starts;
    }

    private static int[] BruteZ(string text)
    {
        var z = new int[text.Length];

        for (var start = 1; start < text.Length; start++)
        {
            var length = 0;

            while (start + length < text.Length && text[length] == text[start + length])
            {
                length++;
            }

            z[start] = length;
        }

        return z;
    }

    private static int[] BruteOddRadii(string text)
    {
        var radii = new int[text.Length];

        for (var center = 0; center < text.Length; center++)
        {
            var radius = 1;

            while (CanExtendOdd(text, center, radius))
            {
                radius++;
            }

            radii[center] = radius;
        }

        return radii;
    }

    private static int[] BruteEvenRadii(string text)
    {
        var radii = new int[text.Length];

        for (var center = 0; center < text.Length; center++)
        {
            var radius = 0;

            while (CanExtendEven(text, center, radius))
            {
                radius++;
            }

            radii[center] = radius;
        }

        return radii;
    }

    private static bool CanExtendOdd(string text, int center, int radius) =>
        center - radius >= 0 && center + radius < text.Length && text[center - radius] == text[center + radius];

    private static bool CanExtendEven(string text, int center, int radius) =>
        center - radius - 1 >= 0 && center + radius < text.Length && text[center - radius - 1] == text[center + radius];

    private static (int Start, int Length) BruteLongestPalindrome(string text)
    {
        var best = (Start: 0, Length: 0);

        for (var start = 0; start < text.Length; start++)
        {
            for (var length = 1; start + length <= text.Length; length++)
            {
                if (IsPalindrome(text.AsSpan(start, length)) && length > best.Length)
                {
                    best = (start, length);
                }
            }
        }

        return best;
    }

    private static bool IsPalindrome(ReadOnlySpan<char> candidate)
    {
        for (var offset = 0; offset < candidate.Length / 2; offset++)
        {
            if (candidate[offset] != candidate[candidate.Length - 1 - offset])
            {
                return false;
            }
        }

        return true;
    }
}
