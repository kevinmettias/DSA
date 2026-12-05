using DSAExperimentation.DataStructures.LinkedList;
using DSAExperimentation.DataStructures.SinglyLinkedList;

namespace DSAExperimentation.Tests.DataStructures.LinkedList;

// The review's linked relations: the random-pointer list's graph is its path plus its reference
// edges, a graph-tier relation because references may share a node or close a cycle.
public sealed partial class RandomPointerSuccessorsTests
{
    [Fact]
    public void Successors_ExposesTheForwardLinkThenTheReference()
    {
        var next = new RandomLinkedListNode<int>(2);
        var reference = new RandomLinkedListNode<int>(3);
        var node = new RandomLinkedListNode<int>(1) { Next = next, Random = reference };

        var children = new RandomPointerSuccessors<int>().Successors(node);

        Assert.Equal(2, children.Count);
        Assert.Same(next, children.Get(0));
        Assert.Same(reference, children.Get(1));
    }

    [Fact]
    public void Successors_OnlyAReference_CompactsToRankZero()
    {
        var reference = new RandomLinkedListNode<int>(3);
        var node = new RandomLinkedListNode<int>(1) { Random = reference };

        var children = new RandomPointerSuccessors<int>().Successors(node);

        Assert.Equal(1, children.Count);
        Assert.Same(reference, children.Get(0));
    }

    [Fact]
    public void Successors_NoEdges_HasNoChildren()
    {
        var children = new RandomPointerSuccessors<int>().Successors(new RandomLinkedListNode<int>(1));

        Assert.Equal(0, children.Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = children.Get(0); });
    }

    [Fact]
    public void Successors_ReferenceNamingTheNextNode_ReportsBothEdges()
    {
        var next = new RandomLinkedListNode<int>(2);
        var node = new RandomLinkedListNode<int>(1) { Next = next, Random = next };

        var children = new RandomPointerSuccessors<int>().Successors(node);

        Assert.Equal(2, children.Count);
        Assert.Same(next, children.Get(0));
        Assert.Same(next, children.Get(1));
    }

    [Fact]
    public void Successors_InvalidRank_Throws()
    {
        var node = new RandomLinkedListNode<int>(1) { Next = new RandomLinkedListNode<int>(2) };

        var children = new RandomPointerSuccessors<int>().Successors(node);

        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = children.Get(1); });
    }
}
