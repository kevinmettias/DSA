using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.LeetCode.Solutions.KthSmallestElementInABST;

// LC 230's promise about its input: the root is a binary search tree, so an in-order walk lists its
// values in order, and 1 <= rank <= n for the n nodes it holds. LeetCode's judge never poses an
// input that breaks it. Generated cases do not always keep it - some ask for a rank past the tree's
// size, where the reference walked off the end and returned None, and some hold a tree whose
// in-order walk is not sorted - so a harness that runs them asks this first.
internal static class KthSmallestElementInABSTPromise
{
    public static bool IsKeptBy(BinaryTreeNode<int>? root, int rank)
        => rank >= 1 && rank <= NodeCount(root) && IsInOrder(root);

    // Walked in order, no value is smaller than the one before it.
    private static bool IsInOrder(BinaryTreeNode<int>? root)
    {
        var pending = new Stack<BinaryTreeNode<int>>();
        PushLeftSpine(root, pending);
        int? previous = null;

        while (pending.Count > 0)
        {
            var node = pending.Pop();

            if (previous > node.Value)
            {
                return false;
            }

            previous = node.Value;
            PushLeftSpine(node.Right, pending);
        }

        return true;
    }

    // The node and its left descendants, deepest last, so the stack hands them back smallest first.
    private static void PushLeftSpine(BinaryTreeNode<int>? node, Stack<BinaryTreeNode<int>> pending)
    {
        for (var at = node; at is not null; at = at.Left)
        {
            pending.Push(at);
        }
    }

    private static int NodeCount(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        return 1 + NodeCount(node.Left) + NodeCount(node.Right);
    }
}
