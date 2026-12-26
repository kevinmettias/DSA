using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;

// LeetCode 110. Balanced Binary Tree: is every node's two subtree heights
// within one of each other?
//
// Three strategies. The bottom-up recursion below folds height computation and the
// balance check into a single pass, returning -1 the moment a subtree is found
// unbalanced and short-circuiting the rest of the walk. The top-down check above it is
// the naive counterpart: at every node it measures each subtree's height from scratch,
// so heights are recomputed once per ancestor and the cost degrades to O(n log n) on a
// balanced tree. The old test's private helper and both of the old benchmark's
// [Benchmark] arms called the bottom-up recursion under different names, so only the
// top-down arm is genuinely new.
//
// The third asks for more: how far apart the two heights are at the worst node. That is the
// height of every node and a greatest value over the nodes, which is what 543 is made of as
// well. There the two heights are added, here one is taken from the other.
[LeetCodeQuestion("balanced-binary-tree", LeetCodeAnswerOrder.AsWritten)]
internal static class BalancedBinaryTreeSolution
{
    private const int UnbalancedHeightMarker = -1;
    private const int MaxAllowedHeightDifference = 1;

    // The naive top-down counterpart to the single-pass recursion below: at this node it
    // measures both subtrees' heights from scratch, rejects an imbalance here, and
    // otherwise recurses to check the children. Every subtree is therefore re-measured
    // once per ancestor, which is the O(n log n) cost the bottom-up arm avoids with its
    // sentinel - but it assumes nothing about when an imbalance is found, and it reaches
    // the same verdict.
    [StrategyRoles(StrategyRole.Reference)]
    public static bool IsBalancedByTopDownHeightCheck(BinaryTreeNode<int>? root)
    {
        if (root is null)
        {
            return true;
        }

        var heightDifference = Math.Abs(Height(root.Left) - Height(root.Right));

        return heightDifference <= MaxAllowedHeightDifference
            && IsBalancedByTopDownHeightCheck(root.Left)
            && IsBalancedByTopDownHeightCheck(root.Right);
    }

    // A subtree's height on its own: one plus the taller child, with an empty tree at
    // zero. This is the O(n) measure the bottom-up arm folds into the balance check and
    // this arm pays once per ancestor.
    private static int Height(BinaryTreeNode<int>? node) =>
        node is null ? 0 : 1 + Math.Max(Height(node.Left), Height(node.Right));

    [StrategyRoles(StrategyRole.Interview)]
    public static bool IsBalancedByHeightRecursion(BinaryTreeNode<int>? root) =>
        HeightOrUnbalanced(root) >= 0;

    public static bool IsBalancedByGreatestDifference(BinaryTreeNode<int>? root) =>
        AssistedFold.KeptAside<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            int, int, HeightAlgebra<BinaryTreeNode<int>>, HeightDifference, Maximum<int>>(root, default, default).Total <= MaxAllowedHeightDifference;

    private static int HeightOrUnbalanced(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        var leftHeight = HeightOrUnbalanced(node.Left);
        var rightHeight = HeightOrUnbalanced(node.Right);

        if (IsUnbalanced(leftHeight, rightHeight))
        {
            return UnbalancedHeightMarker;
        }

        return 1 + Math.Max(leftHeight, rightHeight);
    }

    // This node's subtree is unbalanced when either child already reported the marker,
    // or the two heights it just handed back differ by more than the one allowed.
    private static bool IsUnbalanced(int leftHeight, int rightHeight) =>
        leftHeight < 0 || rightHeight < 0 || Math.Abs(leftHeight - rightHeight) > MaxAllowedHeightDifference;

    // An absent child has height zero, so beside it the other child's height is the difference.
    private readonly struct HeightDifference : IVertexShare<BinaryTreeNode<int>, int, int>
    {
        public int Of(BinaryTreeNode<int> vertex, int help, ReadOnlySpan<int> childHelps) => childHelps switch
        {
            [var left, var right, ..] => Math.Abs(left - right),
            [var only] => only,
            _ => 0,
        };
    }
}
