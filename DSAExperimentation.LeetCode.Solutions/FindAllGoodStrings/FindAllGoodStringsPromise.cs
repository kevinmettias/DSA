namespace DSAExperimentation.LeetCode.Solutions.FindAllGoodStrings;

// LC 1397's promise about its input: s1 and s2 are strings of size n. The statement says "Given the
// strings s1 and s2 of size n" and states "s1.length == n" and "s2.length == n". LeetCode's judge never
// poses a bound of another length. Eight of the dataset's cases pair a mismatched bound with n - case 14
// has n 25 and bounds of 26, case 15 n 45 with 36 and 48, case 17 n 20 with 18 and 20, case 18 n 35 with
// 32 and 44, case 22 n 15 with 16 and 26, case 23 n 30 with 31 and 52, case 24 n 50 with 40 and 40, and
// case 25 n 40 with 79 and 96 - and a bound of another length is no input of LeetCode's. A harness that
// runs them asks this first.
internal static class FindAllGoodStringsPromise
{
    public static bool IsKeptBy(
        int stringLength, FindAllGoodStringsSolution.LowerBound s1, FindAllGoodStringsSolution.UpperBound s2,
        FindAllGoodStringsSolution.ForbiddenSubstring evil) =>
        s1.Text.Length == stringLength && s2.Text.Length == stringLength;
}
