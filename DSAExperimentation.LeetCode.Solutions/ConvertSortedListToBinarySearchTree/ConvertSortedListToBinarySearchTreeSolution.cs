using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.LeetCode.Solutions.ConvertSortedListToBinarySearchTree;

// LeetCode 109. Convert Sorted List to Binary Search Tree: build a
// height-balanced BST from a singly linked list already sorted in ascending
// order.
//
// There is only one strategy here: the original test's private helper and
// the (unimplemented, placeholder) original benchmark agreed on nothing, so
// this is the real algorithm - materialize the list once into an array, then
// pick the midpoint of each remaining [low, high] range as the subtree root,
// exactly the recurrence ConvertSortedArrayToBinarySearchTreeSolution uses
// for LC 108 once the list has been flattened.
[LeetCodeQuestion("convert-sorted-list-to-binary-search-tree", LeetCodeAnswerOrder.AsWritten, AnswerCheck = typeof(ConvertSortedListToBinarySearchTreeAnswerCheck))]
internal static class ConvertSortedListToBinarySearchTreeSolution
{
    public static BinaryTreeNode<int>? BuildByMidpointRecursion(SinglyLinkedListNode<int>? head)
    {
        var values = new List<int>();

        for (var node = head; node is not null; node = node.Next)
        {
            values.Add(node.Value);
        }

        return BuildByMidpointRecursion(values, 0, values.Count - 1);
    }

    private static BinaryTreeNode<int>? BuildByMidpointRecursion(List<int> values, int low, int high)
    {
        if (low > high)
        {
            return null;
        }

        var mid = low + ((high - low) / AlgorithmConstants.HalvingFactor);

        return new BinaryTreeNode<int>(values[mid])
        {
            Left = BuildByMidpointRecursion(values, low, mid - 1),
            Right = BuildByMidpointRecursion(values, mid + 1, high),
        };
    }
}
