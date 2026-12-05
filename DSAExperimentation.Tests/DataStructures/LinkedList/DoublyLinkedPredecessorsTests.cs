using DSAExperimentation.DataStructures.DoublyLinkedList;
using DSAExperimentation.DataStructures.LinkedList;

namespace DSAExperimentation.Tests.DataStructures.LinkedList;

// The review's linked-structure change: the reverse path of a doubly linked list is its own topology,
// so an engine walks Previous with the same contract it walks Next, and the two relations stay
// separate named views.
public sealed partial class DoublyLinkedPredecessorsTests
{
    [Fact]
    public void Successors_InteriorNode_NamesItsPreviousNode()
    {
        var first = new DoublyLinkedListNode<int> { Value = 1 };
        var second = new DoublyLinkedListNode<int> { Value = 2 };
        var third = new DoublyLinkedListNode<int> { Value = 3 };
        first.Next = second;
        second.Previous = first;
        second.Next = third;
        third.Previous = second;

        var predecessors = new DoublyLinkedPredecessors<int>();

        var fromThird = predecessors.Successors(third);
        Assert.Equal(1, fromThird.Count);
        Assert.Same(second, fromThird.Get(0));

        var fromSecond = predecessors.Successors(second);
        Assert.Equal(1, fromSecond.Count);
        Assert.Same(first, fromSecond.Get(0));
    }

    [Fact]
    public void Successors_Head_HasNoPredecessor()
    {
        var head = new DoublyLinkedListNode<int> { Value = 1 };

        var children = new DoublyLinkedPredecessors<int>().Successors(head);

        Assert.Equal(0, children.Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = children.Get(0); });
    }

    [Fact]
    public void Successors_InvalidRank_Throws()
    {
        var previous = new DoublyLinkedListNode<int> { Value = 1 };
        var node = new DoublyLinkedListNode<int> { Value = 2, Previous = previous };

        var children = new DoublyLinkedPredecessors<int>().Successors(node);

        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = children.Get(1); });
    }
}
