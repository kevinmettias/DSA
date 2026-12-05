using DSAExperimentation.Domain.Language.English;

namespace DSAExperimentation.LeetCode.Solutions.DecodeWays;

// LC 91's promise about its input: the test cases are generated so that the answer fits a 32-bit
// integer. LeetCode's judge never poses another. A generated digit string can count more decodings
// than that - the reference's unbounded Python integers answer what the int strategies wrap - so a
// harness that runs them asks this first.
internal static class DecodeWaysPromise
{
    private const int LongestDigits = 100;

    // One past the largest count a signed int holds, so a saturated count stays exact under
    // addition.
    private const long PastInt = int.MaxValue + 1L;

    public static bool IsKeptBy(string digits)
    {
        if (digits.Length < 1 || digits.Length > LongestDigits)
        {
            return false;
        }

        var ways = new long[digits.Length + 1];
        ways[^1] = 1;

        for (var index = digits.Length - 1; index >= 0; index--)
        {
            if (digits[index] != '0')
            {
                ways[index] = ways[index + 1];

                if (HasTwoDigitGroup(digits, index))
                {
                    ways[index] = Math.Min(PastInt, ways[index] + ways[index + 2]);
                }
            }
        }

        return ways[0] < PastInt;
    }

    // Whether the pair starting at `index` spells a code: a first digit in 1..2 and the pair at
    // most 'Z''s number.
    private static bool HasTwoDigitGroup(string digits, int index) =>
        index + 1 < digits.Length && DigitsToNumber(digits, index) <= EnglishLetters.Size;

    private static int DigitsToNumber(string digits, int index) =>
        ((digits[index] - '0') * 10) + (digits[index + 1] - '0');
}
