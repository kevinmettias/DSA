namespace DSAExperimentation.LeetCode.Solutions.MinimumHeightTrees;

// LC 310's promise about its input: it is a tree of n nodes, so it has n - 1 edges. The statement
// states "edges.length == n - 1" and "The given input is guaranteed to be a tree and there will be no
// repeated edges." LeetCode's judge never poses another. Four of the dataset's cases give the wrong
// number of edges - case 18 has 18 edges for 18 nodes, case 24 14 for 14, case 47 14 for 13, and case
// 63 12 for 12 - and the strategies peel a tree's leaves, which such an input is not. A harness that
// runs them asks this first.
internal static class MinimumHeightTreesPromise
{
    public static bool IsKeptBy(int nodeCount, int[][] edges) => edges.Length == nodeCount - 1;
}
