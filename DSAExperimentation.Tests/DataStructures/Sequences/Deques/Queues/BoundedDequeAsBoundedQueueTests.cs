using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// A bounded deque restricted to a bounded queue enqueues at the back, refusing when the deque is full, and
// dequeues from the front. The contract suite holds the rest.
public sealed partial class BoundedDequeAsBoundedQueueTests
{
    [Fact]
    public void TryEnqueue_AFullDeque_IsRefused()
    {
        var queue = new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(1));
        queue.TryEnqueue(1);

        Assert.False(queue.TryEnqueue(2));
    }

    [Fact]
    public void IsFull_AtCapacity_IsTrue()
    {
        var queue = new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(1));

        queue.TryEnqueue(1);

        Assert.True(queue.IsFull);
    }

    [Fact]
    public void TryDequeue_ReadsTheFront()
    {
        var queue = new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(2));
        queue.TryEnqueue(1);
        queue.TryEnqueue(2);

        Assert.True(queue.TryDequeue(out var front));
        Assert.Equal(1, front);
    }

    [Fact]
    public void TryPeek_ReadsTheFrontWithoutRemovingIt()
    {
        var queue = new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(2));
        queue.TryEnqueue(1);

        Assert.True(queue.TryPeek(out var front));
        Assert.Equal((1, 1), (front, queue.Count));
    }

    [Fact]
    public void Count_IsTheDequesCount() => Assert.Equal(0, new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(2)).Count);
}
