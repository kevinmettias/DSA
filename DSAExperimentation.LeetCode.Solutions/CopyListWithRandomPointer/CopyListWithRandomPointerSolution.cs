using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.LeetCode.Solutions.CopyListWithRandomPointer;

// LeetCode 138. Copy List with Random Pointer: deep-copy a singly linked list
// whose nodes each carry a second Random reference to any node in the list
// (including itself, or null) - the clone's Random must resolve to the CLONE of
// whatever the original pointed at, never the original node itself.
//
// A HashMap<original, clone> memoizes every node the first time it's cloned, so
// recursing into an already-visited node - reachable either through Next or
// through Random, in either order - returns its existing clone instead of
// looping forever or allocating a duplicate.
[LeetCodeQuestion("copy-list-with-random-pointer", LeetCodeAnswerOrder.AsWritten)]
internal static class CopyListWithRandomPointerSolution
{
    // LeetCode's shape (ARCHITECTURE 17.4): the list as its judge writes it, [value, random index] per node,
    // and the copy read back the same way. The judge refuses a copy that shares a node with the list it was
    // given, which reads back here as no list at all.
    public static int?[][] CopyByHashMapMemo(int?[][] nodes)
    {
        var head = LeetCodeRandomLists.From(nodes);
        var copy = CopyByHashMapMemo(head);

        if (LeetCodeRandomLists.IsSharingANode(copy, head))
        {
            return [];
        }

        return LeetCodeRandomLists.PairsOf(copy);
    }

    public static RandomLinkedListNode<int>? CopyByHashMapMemo(RandomLinkedListNode<int>? head)
    {
        var clones = new HashMap<RandomLinkedListNode<int>, RandomLinkedListNode<int>>();

        return Clone(head, clones);
    }

    private static RandomLinkedListNode<int>? Clone(
        RandomLinkedListNode<int>? node,
        HashMap<RandomLinkedListNode<int>, RandomLinkedListNode<int>> clones)
    {
        if (node is null)
        {
            return null;
        }

        if (clones.TryGetValue(node, out var existing))
        {
            return existing;
        }

        var clone = new RandomLinkedListNode<int>(node.Value);
        clones.Set(node, clone);
        clone.Next = Clone(node.Next, clones);
        clone.Random = Clone(node.Random, clones);
        return clone;
    }
}
