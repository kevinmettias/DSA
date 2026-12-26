using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.LeetCode.Solutions.SmallestSubtreeWithAllTheDeepestNodes;

// LeetCode 865. Smallest Subtree with all the Deepest Nodes: the deepest subtree
// root that still contains every node at the tree's maximum depth.
//
// Both strategies are the same bottom-up (depth, candidate) recurrence - a tie
// between the two children's depths promotes the answer to the current node, a
// single deeper child hands its own answer straight up. The baseline writes that
// recurrence out by hand over BinaryTreeNode<int>.Left/Right; the composed strategy
// takes the heights from the library's HeightAlgebra and adds only the choice between two
// candidates, DeepestSubtreeAlgebra, and lets this repo's own generic TreeFold engine
// drive the two together - the same "hand-rolled vs. generic repo engine, same O(n) class,
// the difference is composability and dispatch" framing DiameterOfBinaryTreeSolution
// establishes for LC 543.
[LeetCodeQuestion("smallest-subtree-with-all-the-deepest-nodes", LeetCodeAnswerOrder.AsWritten)]
internal static class SmallestSubtreeWithAllTheDeepestNodesSolution
{
    // The textbook answer: plain recursion returning (depth, candidate) per node,
    // written with nothing but the node type's own child references - it is the arm
    // the composed strategy below has to justify itself against.
    public static BinaryTreeNode<int>? SubtreeWithAllDeepestByRecursion(BinaryTreeNode<int>? root)
        => DeepestSubtree(root).Node;

    // This repo's own bottom-up fold: one pass that hands the heights and the candidates
    // up together. The candidate of a node depends on its children's candidates, so unlike
    // a greatest value or a count it cannot be kept beside the walk.
    public static BinaryTreeNode<int>? SubtreeWithAllDeepestByTreeFold(BinaryTreeNode<int>? root)
        => AssistedFold.InPairs<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            int, BinaryTreeNode<int>?, HeightAlgebra<BinaryTreeNode<int>>, DeepestSubtreeAlgebra>(root, default, default).Result;

    private static (int Depth, BinaryTreeNode<int>? Node) DeepestSubtree(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return (-1, null);
        }

        var left = DeepestSubtree(node.Left);
        var right = DeepestSubtree(node.Right);

        if (left.Depth > right.Depth)
        {
            return (left.Depth + 1, left.Node);
        }

        if (right.Depth > left.Depth)
        {
            return (right.Depth + 1, right.Node);
        }

        return (left.Depth + 1, node);
    }
}
