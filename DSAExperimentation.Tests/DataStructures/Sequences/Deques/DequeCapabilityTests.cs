using DequeCapability = DSAExperimentation.DataStructures.Sequences.Deques.IDeque<int>;
using DsaDeque = DSAExperimentation.DataStructures.Sequences.Deques.Deque<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// A deque is the full endpoint relation (architecture review 7.3); stack and queue are facades over
// a subset of it, never a deque that exposes the rest. These laws hold the relation, not the
// CircularBuffer representation, through IDeque.
public sealed partial class DequeCapabilityTests
{
    [Fact]
    public void PopFront_Drain_AnswersInFifoOrder()
    {
        DequeCapability deque = new DsaDeque();
        deque.PushBack(1);
        deque.PushBack(2);
        deque.PushBack(3);

        Assert.Equal([1, 2, 3], DrainFront(deque));
        Assert.Equal(0, deque.Count);
    }

    [Fact]
    public void PopBack_Drain_AnswersInLifoOrder()
    {
        DequeCapability deque = new DsaDeque();
        deque.PushFront(1);
        deque.PushFront(2);
        deque.PushFront(3);

        Assert.Equal([1, 2, 3], DrainBack(deque));
        Assert.Equal(0, deque.Count);
    }

    [Fact]
    public void Peek_ThroughTheContract_ReadsBothEndsWithoutRemoving()
    {
        DequeCapability deque = new DsaDeque();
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
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        DequeCapability deque = new DsaDeque();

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
