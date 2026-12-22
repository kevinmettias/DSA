using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Linked;

// A linked node's forward link names one successor or none, but nothing stops a caller from linking
// a node back into its own list, as LeetCode's cycle problems do. The witnesses therefore promise the
// graph tier, and a graph walk with a visited set reaches each node of a cyclic list once and ends,
// where a tree walk, which keeps no visited set, would go round forever.
public sealed class LinkedSuccessorsCycleTests
{
    [Fact]
    public void GraphWalk_OverACyclicList_ReachesEachNodeOnce()
    {
        var first = new SinglyLinkedListNode<int>(1);
        var second = new SinglyLinkedListNode<int>(2);
        var third = new SinglyLinkedListNode<int>(3);
        first.Next = second;
        second.Next = third;
        third.Next = second;

        var reached = Reduce.Graph<
            LinkedSuccessors<SinglyLinkedListNode<int>, int>, SinglyLinkedListNode<int>,
            LinkedSuccessorsChildren<SinglyLinkedListNode<int>, int>,
            DepthFirstReduceOrder<SinglyLinkedListNode<int>>, NodeCountReduceAlgebra<SinglyLinkedListNode<int>>,
            int, HashVertexSet<SinglyLinkedListNode<int>>>(
            default, first, 0, new HashVertexSet<SinglyLinkedListNode<int>>());

        Assert.Equal(3, reached);
    }

    [Fact]
    public void TryNextView_OverALinkedPath_ReportsEachForwardLinkAndStopsAtTheEnd()
    {
        var first = new SinglyLinkedListNode<int>(1);
        var second = new SinglyLinkedListNode<int>(2);
        first.Next = second;

        var successors = new LinkedSuccessors<SinglyLinkedListNode<int>, int>();

        Assert.True(successors.TryNext(first, out var next));
        Assert.Same(second, next);
        Assert.False(successors.TryNext(second, out _));
    }
}
