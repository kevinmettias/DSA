using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.MaximumSumBSTInBinaryTree;

// LeetCode 1373. Maximum Sum BST in Binary Tree: the largest sum of any subtree of
// this repo's own BinaryTreeNode<int> that is itself a valid binary search tree.
//
// Both strategies start their running best at LeetCode's empty-BST answer, zero:
// LC 1373's own third example ([-4,-2,-5] -> 0) settles that an all-negative tree
// reports 0 rather than its least-negative single node, because the empty subtree is
// itself a valid BST with sum 0. The pre-migration test and benchmark both started
// from int.MinValue instead and so would have answered -2 there; every example either
// of them actually asserted has a positive answer, so nothing they measured changes.
//
// The first two are plain recursions. The third is made of the library's parts: a fold that
// tells of each subtree whether it is a search tree, with its bounds and its sum, and the
// greatest of the sums gathered over the nodes. BinaryTreeChildren leaves a missing child
// out, so which side a lone child is on is asked of the node itself.
[LeetCodeQuestion("maximum-sum-bst-in-binary-tree", LeetCodeAnswerOrder.AsWritten)]
internal static class MaximumSumBSTInBinaryTreeSolution
{
    // The empty subtree is a valid BST, and its sum is the floor on any answer.
    private const int EmptySubtreeSum = 0;

    // The textbook answer: visit every node and, independently of everything already
    // computed, revalidate and re-sum its whole subtree from scratch. O(n) work at
    // each of n nodes, so O(n^2) on a tree whose subtrees really are BST-valid.
    // Deliberately written as plain recursion over the node type - it is the arm the
    // single-pass scan below has to justify itself against.
    public static int MaxSumBSTByRevalidatingEachNode(BinaryTreeNode<int>? root)
    {
        var best = EmptySubtreeSum;
        VisitPreorder(root);
        return best;

        void VisitPreorder(BinaryTreeNode<int>? node)
        {
            if (node is null)
            {
                return;
            }

            if (IsValidBst(node, null, null))
            {
                best = Math.Max(best, Sum(node));
            }

            VisitPreorder(node.Left);
            VisitPreorder(node.Right);
        }
    }

    // One bottom-up post-order pass: each node combines its two already-computed
    // child summaries (IsBst, Min, Max, Sum) into its own, so every subtree is
    // validated and summed exactly once - the same "compute everything a node needs
    // from its two already-folded children" shape TreeMetrics/DiameterAlgebra use.
    public static int MaxSumBSTByBottomUpScan(BinaryTreeNode<int>? root)
    {
        var best = EmptySubtreeSum;
        ScanPostorder(root);
        return best;

        Summary ScanPostorder(BinaryTreeNode<int>? node)
        {
            if (node is null)
            {
                return Summary.OfNothing;
            }

            var left = ScanPostorder(node.Left);
            var right = ScanPostorder(node.Right);
            var summary = Summary.Of(left, node.Value, right);
            best = Math.Max(best, summary.Sum);

            return summary;
        }
    }

    public static int MaxSumBSTByGatheredSums(BinaryTreeNode<int>? root)
        => Math.Max(EmptySubtreeSum, AssistedFold.KeptAside<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            Summary, int, SummaryAlgebra, SumOfSearchTree, Maximum<int>>(root, default, default).Total);

    private static bool IsValidBst(BinaryTreeNode<int>? node, int? min, int? max)
        => node is null || ((min is null || node.Value > min) && (max is null || node.Value < max)
            && IsValidBst(node.Left, min, node.Value) && IsValidBst(node.Right, node.Value, max));

    private static int Sum(BinaryTreeNode<int>? node)
        => node is null ? 0 : NodeSum(node);

    // This node's own value on top of both of its subtree sums.
    private static int NodeSum(BinaryTreeNode<int> node)
        => node.Value + Sum(node.Left) + Sum(node.Right);

    // Everything that is not a search tree reads the same: no bounds, and the empty subtree's sum.
    private readonly record struct Summary(bool IsBst, int Min, int Max, int Sum)
    {
        public static Summary OfNothing => new(IsBst: true, Min: int.MaxValue, Max: int.MinValue, Sum: EmptySubtreeSum);

        public static Summary Of(Summary left, int value, Summary right)
            => left.IsBst && right.IsBst && value > left.Max && value < right.Min
                ? new(true, Math.Min(value, left.Min), Math.Max(value, right.Max), left.Sum + value + right.Sum)
                : new(false, 0, 0, EmptySubtreeSum);
    }

    private readonly struct SummaryAlgebra : IFoldAlgebra<BinaryTreeNode<int>, Summary>
    {
        public Summary Empty => Summary.OfNothing;

        public Summary Combine(BinaryTreeNode<int> node, ReadOnlySpan<Summary> children)
            => Summary.Of(node.Left is null ? Empty : children[0], node.Value, node.Right is null ? Empty : children[^1]);
    }

    private readonly struct SumOfSearchTree : IVertexShare<BinaryTreeNode<int>, Summary, int>
    {
        public int Of(BinaryTreeNode<int> vertex, Summary help, ReadOnlySpan<Summary> childHelps) => help.Sum;
    }
}
