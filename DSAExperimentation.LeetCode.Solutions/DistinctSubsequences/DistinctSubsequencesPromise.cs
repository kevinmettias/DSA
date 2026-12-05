namespace DSAExperimentation.LeetCode.Solutions.DistinctSubsequences;

// LC 115's promise about its input: the test cases are generated so that the answer fits on a
// 32-bit signed integer. LeetCode's judge never poses another. A generated pair of strings can
// count more subsequences than that - the reference's unbounded Python integers answer what the int
// strategies wrap - so a harness that runs them asks this first.
internal static class DistinctSubsequencesPromise
{
    private const int LongestText = 1000;

    // One past the largest count a signed int holds, so a saturated count stays exact under
    // addition.
    private const long PastInt = int.MaxValue + 1L;

    public static bool IsKeptBy(SourceText source, TargetPattern target)
    {
        if (source.Text.Length < 1 || source.Text.Length > LongestText)
        {
            return false;
        }

        if (target.Pattern.Length < 1 || target.Pattern.Length > LongestText)
        {
            return false;
        }

        var matches = new long[target.Pattern.Length + 1];
        matches[0] = 1;

        foreach (var character in source.Text)
        {
            for (var consumed = target.Pattern.Length; consumed >= 1; consumed--)
            {
                if (character == target.Pattern[consumed - 1])
                {
                    matches[consumed] = Math.Min(PastInt, matches[consumed] + matches[consumed - 1]);
                }
            }
        }

        return matches[^1] < PastInt;
    }
}
