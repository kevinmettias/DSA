using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;

// LeetCode 124. Binary Tree Maximum Path Sum: the greatest sum along any
// downward-then-upward path through the tree - not necessarily through the
// root, and not necessarily ending at a leaf on either side.
//
// The interview strategy carries a `ref best` accumulator beside the recursion;
// that avoids widening the return type but is not required. The product fold
// reports two sums instead of one, over the paths down from a vertex and over the
// paths anywhere below it, and needs no state outside. It is this repo's general
// sum over paths: adding two paths keeps the greater, and a vertex counts with its
// value. With every value one it counts the vertices on 543's diameter.
//
// The two are related by a law and not only by their answers. The second sum is only ever
// combined on its way up, so it can stay in one place while the first is folded, and what
// comes out of that is the interview answer: MaxPathSumByPathsKeptAside is its derivation,
// with the greatest sum for `best` and the paths down for the gain. The last one is the
// product fold written out for two places; the program that wrote it found `Math.Max(0, ...)`
// by itself, as the law that a path may also end here.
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

    public static int MaxPathSumByProductFold(BinaryTreeNode<int>? root) =>
        TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            PathSumAlgebra<BinaryTreeNode<int>, MaxPlus<int>, int, NodeValue>, PathSums<int>>(root, default).Anywhere;

    public static int MaxPathSumByPathsKeptAside(BinaryTreeNode<int>? root) =>
        AssistedFold.KeptAside<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, int, int,
            DownwardPathSumAlgebra<BinaryTreeNode<int>, MaxPlus<int>, int, NodeValue>,
            JoinedArms<BinaryTreeNode<int>, MaxPlus<int>, int, NodeValue>, Maximum<int>>(root, default, default).Total;

    [StrategyRoles(StrategyRole.Specialized)]
    public static int MaxPathSumByWrittenOutPathSum(BinaryTreeNode<int>? root) =>
        root is null
            ? int.MinValue
            : BinaryPathSum.Anywhere<
                BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, MaxPlus<int>, int, NodeValue>(
                default, root, default).Anywhere;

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

    private readonly struct NodeValue : IVertexWeight<BinaryTreeNode<int>, int>
    {
        public int Of(BinaryTreeNode<int> vertex) => vertex.Value;
    }
}
