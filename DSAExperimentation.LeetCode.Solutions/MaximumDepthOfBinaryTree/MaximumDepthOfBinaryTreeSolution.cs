using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.LeetCode.Solutions.MaximumDepthOfBinaryTree;

// LeetCode 104. Maximum Depth of Binary Tree: the number of nodes along the
// longest path from the root down to the farthest leaf.
//
// Every strategy computes the same 1 + max(left, right). One is written by hand and
// one is this repo's height metric. The other two do not mention a height: a depth is
// the sum over all paths down from the root, where adding two paths keeps the longer
// and a path's value is one for each vertex on it. Counting vertices, the diameter, the
// nearest leaf and the greatest path sum are the same sum with other additions and
// weights, so see 543, 111 and 124. The last strategy is what is left of the third once
// a vertex is known to have two places; Generated/Derivations/BinaryTreeFolds.md in the
// learning project shows how it comes down to the first.
[LeetCodeQuestion("maximum-depth-of-binary-tree", LeetCodeAnswerOrder.AsWritten)]
internal static class MaximumDepthOfBinaryTreeSolution
{
    // Textbook baseline: plain recursion, stopping at null.
    [StrategyRoles(StrategyRole.Reference)]
    public static int MaxDepthByRecursion(BinaryTreeNode<int>? root) =>
        root is null ? 0 : DepthBelow(root);

    // One level, plus whichever subtree reaches deeper.
    private static int DepthBelow(BinaryTreeNode<int> node)
        => 1 + Math.Max(MaxDepthByRecursion(node.Left), MaxDepthByRecursion(node.Right));

    // This repo's own height metric.
    [StrategyRoles(StrategyRole.Composed)]
    public static int MaxDepthByTreeMetrics(BinaryTreeNode<int>? root) =>
        TreeMetrics.Height<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root);

    // The general sum over the paths down, over any tree. Where there is no path there
    // is no longest one either, so the empty tree is asked about first.
    [StrategyRoles(StrategyRole.Composed)]
    public static int MaxDepthByPathSum(BinaryTreeNode<int>? root) =>
        root is null
            ? 0
            : TreeFold.Fold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                DownwardPathSumAlgebra<BinaryTreeNode<int>, MaxPlus<int>, int, EqualWeight<BinaryTreeNode<int>, int>>, int>(root, new(new(1)));

    // The same sum, written out by a program for a vertex with two places.
    [StrategyRoles(StrategyRole.Specialized)]
    public static int MaxDepthByWrittenOutPathSum(BinaryTreeNode<int>? root) =>
        root is null
            ? 0
            : BinaryPathSum.Downward<
                BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, MaxPlus<int>, int, EqualWeight<BinaryTreeNode<int>, int>>(
                default, root, new(1));
}
