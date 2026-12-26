using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.LeetCode.Solutions.DecodeWays;

// LeetCode 91. Decode Ways: count the ways a digit string decodes to a letter
// sequence under 'A'=1 .. 'Z'=26, where a '0' can only ever appear as the second
// digit of a valid two-digit group.
//
// Both strategies solve the same one-dimensional recurrence - decode(i) = the
// number of ways to decode digits[i..] - and differ only in evaluation order: bottom-up
// tabulation fills an array from the end backwards, top-down memoization lets this
// repo's own Memoizer cache the same recurrence written as ordinary recursion.
//
// The highest code is the last letter's number (Domain/Language/English's EnglishLetters), which
// both arms read (ARCHITECTURE §17.5).
[LeetCodeQuestion("decode-ways", LeetCodeAnswerOrder.AsWritten, Promise = typeof(DecodeWaysPromise))]
internal static class DecodeWaysSolution
{
    private const int TwoDigitGroupLength = 2;

    // The textbook answer: a BCL int[] filled from the end, dp[index] = ways to decode
    // digits[index..]. Deliberately written without this repo's primitives - it is the arm
    // the memoized strategy below has to justify itself against.
    public static int CountDecodingsByTabulation(string digits)
    {
        var dp = new int[digits.Length + 1];
        dp[digits.Length] = 1;

        for (var index = digits.Length - 1; index >= 0; index--)
        {
            FillTabulationCell(digits, dp, index);
        }

        return dp[0];
    }

    private static void FillTabulationCell(string digits, int[] dp, int index)
    {
        if (digits[index] == '0')
        {
            return;
        }

        dp[index] = dp[index + 1];

        if (index + 1 >= digits.Length)
        {
            return;
        }

        var span = digits.AsSpan(index, TwoDigitGroupLength);
        var twoDigit = int.Parse(span);

        if (twoDigit <= EnglishLetters.Size)
        {
            dp[index] += dp[index + TwoDigitGroupLength];
        }
    }

    // This repo's own top-down engine: Memoizer.Memoize caches decode(i) the
    // first time each index is reached, so the recurrence reads as ordinary
    // recursion with no hand-rolled cache dictionary.
    public static int CountDecodingsByMemoization(string digits) =>
        Memoizer.Memoize<int, int>(0, new WaysFromDecodedIndex(digits));

    // Whether the pair starting at `index` spells a code at all: false when there
    // is no room for a second digit, and false when the pair runs past 'Z'.
    // A decoding walks from the beginning of the digits to their end, a letter a step. A step weighs 1 if the digits it passes
    // over are a letter and 0 if not, so the sum counts the walks that are decodings.
    public static int CountDecodingsByLineWalk(string digits) =>
        LineWalks.To<PlusTimes<int>, int, LettersPassed>(new(digits), digits.Length);

    // The same sum with the longest step fixed: a loop with a variable for each result still needed, which a program worked
    // out from the general one.
    [StrategyRoles(StrategyRole.Specialized)]
    public static int CountDecodingsByWrittenOutWalk(string digits) =>
        ShortStepWalks.ReachingTwo<PlusTimes<int>, int, LettersPassed>(new(digits), digits.Length);

    private static bool HasTwoDigitGroup(string digits, int index)
    {
        if (index + 1 >= digits.Length)
        {
            return false;
        }

        var span = digits.AsSpan(index, TwoDigitGroupLength);
        var twoDigit = int.Parse(span);

        return twoDigit <= EnglishLetters.Size;
    }

    // The recurrence, as a named type: an index past the end is one way, a leading
    // '0' is none, and otherwise one digit carries the ways from the next index
    // while a pair that spells a code adds the ways from two on.
    private sealed class WaysFromDecodedIndex(string digits) : IRecurrence<int, int>
    {
        public int Replay(int index, IRecurrence<int, int> rest)
        {
            if (index == digits.Length)
            {
                return 1;
            }

            if (digits[index] == '0')
            {
                return 0;
            }

            var total = rest.Replay(index + 1, rest);

            if (HasTwoDigitGroup(digits, index))
            {
                total += rest.Replay(index + TwoDigitGroupLength, rest);
            }

            return total;
        }
    }

    private readonly struct LettersPassed(string digits) : IStepWeights<int>
    {
        public int Longest => TwoDigitGroupLength;

        public int Of(int place, int length)
        {
            var first = place - length;
            var isLetter = digits[first] != '0' && (length == 1 || HasTwoDigitGroup(digits, first));

            return isLetter ? 1 : 0;
        }
    }
}
