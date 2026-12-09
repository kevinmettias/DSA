using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using FifoModel = System.Collections.Generic.Queue<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The queue laws (IQueue; program S), held by every implementation - the circular and linked queues, any deque
// restricted to a queue, and a queue composed from two stacks - over seeded random scripts of enqueues and
// dequeues checked against the BCL's queue after every step: the count, the front a peek reads without removing
// it, and the element a dequeue removes, first in first out; an empty queue's try-forms answer false.
public abstract class QueueContractTests<TQueue>
    where TQueue : IQueue<int>
{
    [Fact]
    public void Script_OfEnqueuesAndDequeues_AgreesWithAFifoModel() =>
        SeededScripts.Run<TQueue, FifoModel>(Create, () => new FifoModel(), StepAndCompare);

    [Fact]
    public void TryDequeue_AnEmptyQueue_AnswersFalse() => Assert.False(Create().TryDequeue(out _));

    [Fact]
    public void TryPeek_AnEmptyQueue_AnswersFalse() => Assert.False(Create().TryPeek(out _));

    [Fact]
    public void TryPeek_ReadsTheFrontWithoutRemovingIt()
    {
        var queue = Create();
        queue.Enqueue(1);
        queue.Enqueue(2);

        Assert.True(queue.TryPeek(out var front));
        Assert.Equal((1, 2), (front, queue.Count));
    }

    // The implementation under test, empty.
    protected abstract TQueue Create();

    // One step, then the count and the front compared.
    private static void StepAndCompare(Random random, ref TQueue queue, FifoModel model)
    {
        Apply(random, ref queue, model);
        Assert.Equal(model.Count, queue.Count);
        Assert.Equal(model.TryPeek(out var expected), queue.TryPeek(out var actual));
        Assert.Equal(expected, actual);
    }

    // An enqueue three times in five, otherwise a dequeue, applied to both.
    private static void Apply(Random random, ref TQueue queue, FifoModel model)
    {
        if (random.Next(5) < 3)
        {
            var item = random.Next();
            queue.Enqueue(item);
            model.Enqueue(item);
            return;
        }

        Assert.Equal(model.TryDequeue(out var expected), queue.TryDequeue(out var actual));
        Assert.Equal(expected, actual);
    }
}
