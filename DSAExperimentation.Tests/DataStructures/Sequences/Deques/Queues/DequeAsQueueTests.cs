using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// A deque restricted to a queue enqueues at the deque's back and dequeues from its front. The contract suite holds
// the rest over both deques.
public sealed partial class DequeAsQueueTests
{
    [Fact]
    public void Enqueue_PushesAtTheDequesBack()
    {
        var deque = new Deque<int>();
        var queue = new DequeAsQueue<int, Deque<int>>(deque);
        queue.Enqueue(1);

        queue.Enqueue(2);

        Assert.True(deque.TryPeekBack(out var back));
        Assert.Equal(2, back);
    }

    [Fact]
    public void TryDequeue_PopsTheDequesFront()
    {
        var deque = new Deque<int>();
        deque.PushFront(5);

        Assert.True(new DequeAsQueue<int, Deque<int>>(deque).TryDequeue(out var front));
        Assert.Equal(5, front);
    }

    [Fact]
    public void TryPeek_ReadsTheDequesFront()
    {
        var deque = new Deque<int>();
        deque.PushBack(3);

        Assert.True(new DequeAsQueue<int, Deque<int>>(deque).TryPeek(out var front));
        Assert.Equal(3, front);
    }

    [Fact]
    public void Count_IsTheDequesCount()
    {
        var deque = new Deque<int>();
        deque.PushBack(3);

        Assert.Equal(1, new DequeAsQueue<int, Deque<int>>(deque).Count);
    }
}
