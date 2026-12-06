using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// A solution-shaped class for the input check's tests, outside the solutions project and never enrolled.
// Both strategies reverse the list they are handed and then write the original values back along the new
// links, so reading the list's values gives what it held before while its links do not: a value-only
// comparison would miss it, and the node walk must not. One states the rewrite, as a real strategy would.
[LeetCodeQuestion("reverse-linked-list", LeetCodeAnswerOrder.AsWritten)]
internal static class RelinkingProbeSolution
{
    public static int CountByRelinkAndRestore(SinglyLinkedListNode<int>? head) => RelinkAndRestore(head);

    [RewritesInput]
    public static int CountByDeclaredRelinkAndRestore(SinglyLinkedListNode<int>? head) => RelinkAndRestore(head);

    private static int RelinkAndRestore(SinglyLinkedListNode<int>? head)
    {
        var values = new List<int>();

        for (var node = head; node is not null; node = node.Next)
        {
            values.Add(node.Value);
        }

        SinglyLinkedListNode<int>? reversed = null;

        for (var node = head; node is not null;)
        {
            var next = node.Next;
            node.Next = reversed;
            reversed = node;
            node = next;
        }

        var index = 0;

        for (var node = reversed; node is not null; node = node.Next)
        {
            node.Value = values[index++];
        }

        return values.Count;
    }
}
