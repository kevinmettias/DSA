using BoundedQueueCapability = DSAExperimentation.DataStructures.Sequences.Deques.Queues.IBoundedQueue<int>;
using DsaBoundedQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.BoundedQueue<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The bound is an access constraint, not a mechanism (architecture review 7.3): it refuses the
// next insertion and changes nothing already held, which is the law these tests state through the
// capability rather than the facade.
public sealed partial class BoundedQueueCapabilityTests
{
    private const int Capacity = 2;

    [Fact]
    public void Full_ThroughTheContract_RefusesFurtherEnqueueAndKeepsTheElementsHeld()
    {
        BoundedQueueCapability queue = new DsaBoundedQueue(Capacity);
        Assert.True(queue.TryEnqueue(1));
        Assert.True(queue.TryEnqueue(2));

        Assert.True(queue.IsFull);
        Assert.False(queue.TryEnqueue(3));
        Assert.Equal(Capacity, queue.Count);
        Assert.True(queue.TryPeek(out var front));
        Assert.Equal(1, front);
    }

    [Fact]
    public void Drain_ThroughTheContract_AnswersInFifoOrderAndFreesCapacity()
    {
        BoundedQueueCapability queue = new DsaBoundedQueue(Capacity);
        queue.TryEnqueue(1);
        queue.TryEnqueue(2);

        Assert.True(queue.TryDequeue(out var first));
        Assert.Equal(1, first);
        Assert.False(queue.IsFull);
        Assert.True(queue.TryEnqueue(3));

        var drained = new List<int>();
        while (queue.TryDequeue(out var item))
        {
            drained.Add(item);
        }

        Assert.Equal([2, 3], drained);
    }
}
