namespace DSAExperimentation.LeetCode.Solutions.MaximumGeneticDifferenceQuery;

// LC 1938's promise about its input: every query names a node of the tree and a value in LeetCode's
// range. The statement states "0 <= nodei <= parents.length - 1" and "0 <= vali <= 2 * 10^5".
// LeetCode's judge never poses another. Six of the dataset's cases break it - case 28 asks about node
// 49 of a 49-node tree, whose nodes are 0 to 48, and cases 18, 54, 31, 42 and 51 ask about values
// 210000, 210000, 300000, 262144 and 327680, past 2 * 10^5. A harness that runs them asks this first.
internal static class MaximumGeneticDifferenceQueryPromise
{
    // The statement's "2 * 10^5".
    private const int LargestQueryValue = 200_000;

    public static bool IsKeptBy(int[] parents, int[][] queries) =>
        queries.All(query => query[0] >= 0 && query[0] < parents.Length
            && query[1] >= 0 && query[1] <= LargestQueryValue);
}
