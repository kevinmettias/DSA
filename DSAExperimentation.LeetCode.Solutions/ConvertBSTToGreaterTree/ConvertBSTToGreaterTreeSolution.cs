using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.LeetCode.Solutions.ConvertBSTToGreaterTree;

// LeetCode 538. Convert BST to Greater Tree: every node's value becomes the sum of
// itself and everything strictly greater in the tree, mutated in place.
//
// Each node needs the sum of what comes after it, so the walk goes backwards: ConvertByReverseInOrder is that walk by
// hand, and ConvertByInOrderHooks is the library's in-order walk with its slots mirrored, and a hook that adds up.
[LeetCodeQuestion("convert-bst-to-greater-tree", LeetCodeAnswerOrder.AsWritten)]
internal static class ConvertBSTToGreaterTreeSolution
{
    // The textbook baseline: a hand-rolled recursive reverse in-order walk
    // accumulating a running sum. Deliberately written without this repo's
    // traversal primitives - only the tree it is handed is a repo type.
    [RewritesInput]
    public static BinaryTreeNode<int>? ConvertByReverseInOrder(BinaryTreeNode<int>? root)
    {
        var runningSum = 0;
        VisitReverseInOrder(root, ref runningSum);
        return root;

        static void VisitReverseInOrder(BinaryTreeNode<int>? node, ref int runningSum)
        {
            if (node is null)
            {
                return;
            }

            VisitReverseInOrder(node.Right, ref runningSum);
            runningSum += node.Value;
            node.Value = runningSum;
            VisitReverseInOrder(node.Left, ref runningSum);
        }
    }

    // The library's in-order walk from its end, with the running sum in the hook.
    [RewritesInput]
    public static BinaryTreeNode<int>? ConvertByInOrderHooks(BinaryTreeNode<int>? root)
    {
        InOrderTraversal.WalkBackwards(root, default(RunningSumHooks));

        return root;
    }

    // Gives each node the sum of its own value and of all that were visited before it. The sum is the hook's own, so the
    // struct is mutable by design.
    private struct RunningSumHooks : IInOrderHooks<int>
    {
        private int _sum;

        public void Visit(BinaryTreeNode<int> node, int depth)
        {
            _sum += node.Value;
            node.Value = _sum;
        }
    }
}
