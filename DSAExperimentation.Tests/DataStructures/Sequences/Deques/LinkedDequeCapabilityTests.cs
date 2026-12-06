using DequeCapability = DSAExperimentation.DataStructures.Sequences.Deques.IDeque<int>;
using LinkedDequeWitness = DSAExperimentation.DataStructures.Sequences.Deques.LinkedDeque<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The second representation of the both-ended capability (architecture review, sequences discussion):
// the laws the circular-buffer witness answers, now over linked nodes, so IDeque names the relation
// rather than the representation.
public sealed partial class LinkedDequeCapabilityTests
{
    [Fact]
    public void PopFront_ThroughTheContract_AnswersInFifoOrder()
    {
        DequeCapability deque = new LinkedDequeWitness();
        deque.PushBack(1);
        deque.PushBack(2);
        deque.PushBack(3);

        Assert.Equal([1, 2, 3], DrainFront(deque));
        Assert.Equal(0, deque.Count);
    }

    [Fact]
    public void PopBack_ThroughTheContract_AnswersInLifoOrder()
    {
        DequeCapability deque = new LinkedDequeWitness();
        deque.PushFront(1);
        deque.PushFront(2);
        deque.PushFront(3);

        Assert.Equal([1, 2, 3], DrainBack(deque));
        Assert.Equal(0, deque.Count);
    }

    [Fact]
    public void Peek_ThroughTheContract_ReadsBothEndsWithoutRemoving()
    {
        DequeCapability deque = new LinkedDequeWitness();
        deque.PushBack(1);
        deque.PushBack(2);
        deque.PushFront(0);

        Assert.True(deque.TryPeekFront(out var front));
        Assert.True(deque.TryPeekBack(out var back));
        Assert.Equal(0, front);
        Assert.Equal(2, back);
        Assert.Equal(3, deque.Count);
    }

    [Fact]
    public void InterleavedEnds_ThroughTheContract_KeepTheContract()
    {
        DequeCapability deque = new LinkedDequeWitness();
        deque.PushBack(2);
        deque.PushFront(1);
        deque.PushBack(3);

        Assert.True(deque.TryPopBack(out var last));
        Assert.Equal(3, last);
        deque.PushFront(0);

        Assert.Equal([0, 1, 2], DrainFront(deque));
    }

    [Fact]
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        DequeCapability deque = new LinkedDequeWitness();

        Assert.False(deque.TryPeekFront(out _));
        Assert.False(deque.TryPeekBack(out _));
        Assert.False(deque.TryPopFront(out _));
        Assert.False(deque.TryPopBack(out _));
    }

    private static List<int> DrainFront(DequeCapability deque)
    {
        var drained = new List<int>();
        while (deque.TryPopFront(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }

    private static List<int> DrainBack(DequeCapability deque)
    {
        var drained = new List<int>();
        while (deque.TryPopBack(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
