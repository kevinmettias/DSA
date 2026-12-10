using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The cap is the only thing the general arm adds: it refuses at the capacity, reads the injected queue's front and
// count, and refuses a capacity below one. The contract suite holds the rest.
public sealed partial class CappedQueueTests
{
    [Fact]
    public void TryEnqueue_AtTheCapacity_IsRefused()
    {
        var queue = new CappedQueue<int, LinkedQueue<int>>(1, new());
        queue.TryEnqueue(1);

        Assert.False(queue.TryEnqueue(2));
    }

    [Fact]
    public void IsFull_AtTheCapacity_IsTrue()
    {
        var queue = new CappedQueue<int, LinkedQueue<int>>(1, new());

        queue.TryEnqueue(1);

        Assert.True(queue.IsFull);
    }

    [Fact]
    public void TryDequeue_AfterTwoEnqueues_TakesTheFirst()
    {
        var queue = new CappedQueue<int, LinkedQueue<int>>(2, new());
        queue.TryEnqueue(1);
        queue.TryEnqueue(2);

        Assert.Equal((true, 1), (queue.TryDequeue(out var first), first));
    }

    [Fact]
    public void TryPeek_AnEmptyQueue_IsFalse() => Assert.False(new CappedQueue<int, LinkedQueue<int>>(1, new()).TryPeek(out _));

    [Fact]
    public void Count_IsTheInjectedQueuesCount() => Assert.Equal(0, new CappedQueue<int, LinkedQueue<int>>(1, new()).Count);

    [Fact]
    public void CappedQueue_ACapacityBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new CappedQueue<int, LinkedQueue<int>>(0, new()));

    [Fact]
    public void CappedQueue_AQueueHoldingAnItem_IsRefused()
    {
        var items = new LinkedQueue<int>();
        items.Enqueue(1);

        Assert.Throws<ArgumentException>(() => new CappedQueue<int, LinkedQueue<int>>(2, items));
    }
}
