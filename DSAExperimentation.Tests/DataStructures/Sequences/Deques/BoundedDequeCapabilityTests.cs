using BoundedDequeCapability = DSAExperimentation.DataStructures.Sequences.Deques.IBoundedDeque<int>;
using DsaBoundedDeque = DSAExperimentation.DataStructures.Sequences.Deques.BoundedDeque<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The review's endpoint capabilities, the bounded both-ended configuration: refusals rather than
// growth, nothing dropped, and both ends still usable.
public sealed partial class BoundedDequeCapabilityTests
{
    private const int Capacity = 2;

    [Fact]
    public void Full_ThroughTheContract_RefusesEitherPushAndKeepsBothEnds()
    {
        BoundedDequeCapability deque = new DsaBoundedDeque(Capacity);
        Assert.True(deque.TryPushFront(2));
        Assert.True(deque.TryPushBack(3));

        Assert.True(deque.IsFull);
        Assert.False(deque.TryPushFront(1));
        Assert.False(deque.TryPushBack(4));
        Assert.True(deque.TryPeekFront(out var front));
        Assert.True(deque.TryPeekBack(out var back));
        Assert.Equal(2, front);
        Assert.Equal(3, back);
    }

    [Fact]
    public void Pops_ThroughTheContract_FreeCapacityForEitherEnd()
    {
        BoundedDequeCapability deque = new DsaBoundedDeque(Capacity);
        deque.TryPushBack(1);
        deque.TryPushBack(2);

        Assert.True(deque.TryPopFront(out var first));
        Assert.Equal(1, first);
        Assert.False(deque.IsFull);
        Assert.True(deque.TryPushFront(0));

        Assert.True(deque.TryPopBack(out var last));
        Assert.Equal(2, last);
        Assert.True(deque.TryPopFront(out var retained));
        Assert.Equal(0, retained);
    }

    [Fact]
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        BoundedDequeCapability deque = new DsaBoundedDeque(Capacity);

        Assert.False(deque.TryPeekFront(out _));
        Assert.False(deque.TryPeekBack(out _));
        Assert.False(deque.TryPopFront(out _));
        Assert.False(deque.TryPopBack(out _));
        Assert.Equal(0, deque.Count);
    }
}
