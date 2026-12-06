using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using QueueCapability = DSAExperimentation.DataStructures.Sequences.Deques.Queues.IQueue<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// Stated through IQueue rather than the facade (architecture review 7.3), so any representation
// that satisfies the relation answers the same laws.
public sealed partial class QueueCapabilityTests
{
    [Fact]
    public void Drain_ThroughTheContract_AnswersInFifoOrder()
    {
        QueueCapability queue = new DsaQueue();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);

        Assert.Equal([1, 2, 3], Drain(queue));
        Assert.Equal(0, queue.Count);
    }

    [Fact]
    public void TryPeek_ThroughTheContract_ReadsWithoutRemoving()
    {
        QueueCapability queue = new DsaQueue();
        queue.Enqueue(1);
        queue.Enqueue(2);

        Assert.True(queue.TryPeek(out var front));
        Assert.Equal(1, front);
        Assert.Equal(2, queue.Count);
    }

    [Fact]
    public void Empty_ThroughTheContract_TryFormsAnswerFalse()
    {
        QueueCapability queue = new DsaQueue();

        Assert.False(queue.TryPeek(out var peeked));
        Assert.False(queue.TryDequeue(out var dequeued));
        Assert.Equal(0, peeked);
        Assert.Equal(0, dequeued);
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
