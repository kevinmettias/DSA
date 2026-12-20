using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;

// LeetCode 124. Binary Tree Maximum Path Sum: the greatest sum along any
// downward-then-upward path through the tree - not necessarily through the
// root, and not necessarily ending at a leaf on either side.
//
// Two strategies show an implementation choice beside a mathematical
// representation. The interview strategy carries a `ref best` accumulator
// beside the recursion; that avoids widening the return type but is not
// required. The product-fold strategy generalizes the algebra's report to
// (BestDownwardGain, BestPathAnywhere), making maximum path sum a pure product
// fold on TreeFold with no external mutable state - the same shape diameter
// uses for (height, best path).
[LeetCodeQuestion("binary-tree-maximum-path-sum", LeetCodeAnswerOrder.AsWritten)]
internal static class BinaryTreeMaximumPathSumSolution
{
    [StrategyRoles(StrategyRole.Interview)]
    public static int MaxPathSumByGainRecursion(BinaryTreeNode<int>? root)
    {
        var best = int.MinValue;
        Gain(root, ref best);

        return best;
    }

    [StrategyRoles(StrategyRole.Composed)]
    public static int MaxPathSumByProductFold(BinaryTreeNode<int>? root) =>
        TreeFold.Fold<
            BinaryTreeNode<int>,
            BinaryTreeTopology<int>,
            BinaryTreeChildren<int>,
            ProductGainAlgebra,
            (int DownwardGain, int BestPathAnywhere)>(root).BestPathAnywhere;

    private static int Gain(BinaryTreeNode<int>? node, ref int best)
    {
        if (node is null)
        {
            return 0;
        }

        var leftGain = Gain(node.Left, ref best);
        var left = Math.Max(0, leftGain);
        var rightGain = Gain(node.Right, ref best);
        var right = Math.Max(0, rightGain);

        best = Math.Max(best, node.Value + left + right);

        return node.Value + Math.Max(left, right);
    }

    private readonly struct ProductGainAlgebra
        : IFoldAlgebra<BinaryTreeNode<int>, (int DownwardGain, int BestPathAnywhere)>
    {
        public (int DownwardGain, int BestPathAnywhere) Empty => (0, int.MinValue);

        public (int DownwardGain, int BestPathAnywhere) Combine(
            BinaryTreeNode<int> node,
            ReadOnlySpan<(int DownwardGain, int BestPathAnywhere)> children)
        {
            var left = children.Length > 0 ? children[0] : Empty;
            var right = children.Length > 1 ? children[1] : Empty;
            var downward = node.Value + Math.Max(0, Math.Max(left.DownwardGain, right.DownwardGain));
            var best = Math.Max(
                Math.Max(left.BestPathAnywhere, right.BestPathAnywhere),
                node.Value + Math.Max(0, left.DownwardGain) + Math.Max(0, right.DownwardGain));

            return (downward, best);
        }
    }
}
