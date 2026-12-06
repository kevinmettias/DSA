using DsaSinglyNode = DSAExperimentation.DataStructures.Sequences.Linked.SinglyLinkedListNode<int>;
using LinkedPath = DSAExperimentation.DataStructures.Sequences.Linked.LinkedSuccessors<DSAExperimentation.DataStructures.Sequences.Linked.SinglyLinkedListNode<int>, int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Linked;

// The review's linked-structure change: the forward path is a tree-tier successor relation, so an
// engine written against the graph contracts walks a linked list unchanged. These tests hold the
// path's laws through the topology contract.
public sealed partial class LinkedSuccessorsTests
{
    [Fact]
    public void Successors_InteriorNode_NamesItsNextNode()
    {
        var first = new DsaSinglyNode(1);
        var second = new DsaSinglyNode(2);
        var third = new DsaSinglyNode(3);
        first.Next = second;
        second.Next = third;

        var successors = new LinkedPath();

        var fromFirst = successors.Successors(first);
        Assert.Equal(1, fromFirst.Count);
        Assert.Same(second, fromFirst.Get(0));

        var fromSecond = successors.Successors(second);
        Assert.Equal(1, fromSecond.Count);
        Assert.Same(third, fromSecond.Get(0));
    }

    [Fact]
    public void Successors_LastNode_HasNoSuccessor()
    {
        var last = new DsaSinglyNode(3);

        var children = new LinkedPath().Successors(last);

        Assert.Equal(0, children.Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => children.Get(0));
    }

    [Fact]
    public void Successors_InvalidRank_Throws()
    {
        var first = new DsaSinglyNode(1) { Next = new DsaSinglyNode(2) };

        var children = new LinkedPath().Successors(first);

        Assert.Throws<ArgumentOutOfRangeException>(() => children.Get(1));
    }
}
