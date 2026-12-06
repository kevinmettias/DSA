using LinkedQueueWitness = DSAExperimentation.DataStructures.Sequences.Deques.Queues.LinkedQueue<int>;
using QueueCapability = DSAExperimentation.DataStructures.Sequences.Deques.Queues.IQueue<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The second representation of the queue relation (architecture review, sequences discussion): the
// same IQueue laws the circular-buffer witness answers, now with a linked store whose head and tail
// keep both ends constant-time.
public sealed partial class LinkedQueueCapabilityTests
{
    [Fact]
    public void Drain_ThroughTheContract_AnswersInFifoOrder()
    {
        QueueCapability queue = new LinkedQueueWitness();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);

        Assert.Equal([1, 2, 3], Drain(queue));
        Assert.Equal(0, queue.Count);
    }

    [Fact]
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        QueueCapability queue = new LinkedQueueWitness();

        Assert.False(queue.TryPeek(out var peeked));
        Assert.False(queue.TryDequeue(out var dequeued));
        Assert.Equal(0, peeked);
        Assert.Equal(0, dequeued);
    }

    [Fact]
    public void DrainToEmpty_ThenEnqueueAgain_KeepsTailAligned()
    {
        QueueCapability queue = new LinkedQueueWitness();
        queue.Enqueue(1);
        Assert.True(queue.TryDequeue(out var first));
        Assert.Equal(1, first);

        queue.Enqueue(2);
        queue.Enqueue(3);

        Assert.Equal([2, 3], Drain(queue));
    }

    private static List<int> Drain(QueueCapability queue)
    {
        var drained = new List<int>();
        while (queue.TryDequeue(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
