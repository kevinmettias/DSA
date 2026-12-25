using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.Fixtures;

internal static class BinaryTrees
{
    // A complete, perfectly balanced tree - the easy case for both fold strategies,
    // recursion depth stays O(log n).
    public static BinaryTreeNode<int> Balanced(int nodeCount) => Complete([.. Enumerable.Range(0, nodeCount)]);

    // The complete tree LeetCode's gapless level-order array describes: node i's children
    // are the values at 2i + 1 and 2i + 2. A level order holds at least the root, so the
    // tree is never empty.
    public static BinaryTreeNode<int> Complete(int[] levelOrder)
    {
        var nodeCount = levelOrder.Length;
        var nodes = Array.ConvertAll(levelOrder, value => new BinaryTreeNode<int>(value));

        for (var i = 0; i < nodeCount; i++)
        {
            var left = AlgorithmConstants.BranchingFactor * i + 1;
            var right = left + 1;
            nodes[i].Left = left < nodeCount ? NodeAt(nodes, left) : null;
            nodes[i].Right = right < nodeCount ? NodeAt(nodes, right) : null;
        }

        return nodes[0];
    }

    private static BinaryTreeNode<int> NodeAt(BinaryTreeNode<int>[] nodes, int index) => nodes[index];

    // A degenerate, right-only chain - the case IterativeFoldEvaluation exists for
    // (RecursiveFoldEvaluation's call stack grows with nodeCount here, not log(nodeCount)).
    public static BinaryTreeNode<int> Skewed(int nodeCount)
    {
        var root = new BinaryTreeNode<int>(0);
        var current = root;

        for (var i = 1; i < nodeCount; i++)
        {
            var next = new BinaryTreeNode<int>(i);
            current.Right = next;
            current = next;
        }

        return root;
    }

    // A node-for-node copy, for a benchmark whose strategy rewrites Left/Right in place:
    // the arm copies its setup tree on every invocation so each one starts from the same
    // shape, and the copy is O(n) where rebuilding by insertion would be O(n log n).
    public static BinaryTreeNode<int> Clone(BinaryTreeNode<int> node) => new(node.Value)
    {
        Left = node.Left is null ? null : Clone(node.Left),
        Right = node.Right is null ? null : Clone(node.Right),
    };
}
