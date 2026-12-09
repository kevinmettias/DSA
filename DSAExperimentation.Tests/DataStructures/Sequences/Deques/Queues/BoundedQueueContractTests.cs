using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using FifoModel = System.Collections.Generic.Queue<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The bounded queue laws (IBoundedQueue; program S), held by BoundedQueue and any bounded deque restricted to a
// bounded queue, over seeded random scripts at a small capacity checked against the BCL's queue after every step:
// an enqueue is refused exactly when the queue holds its capacity, which IsFull reports, and otherwise the queue
// is first in first out.
public abstract class BoundedQueueContractTests<TQueue>
    where TQueue : IBoundedQueue<int>
{
    private const int Capacity = 4;
    private const int Seed = 2026;
    private const int Scripts = 40;
    private const int LongestScript = 120;

    [Fact]
    public void Script_AtASmallCapacity_AgreesWithABoundedFifoModel()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var queue = Create(Capacity);
            var model = new FifoModel();

            for (var step = 0; step < random.Next(1, LongestScript); step++)
            {
                Apply(random, queue, model);
                Assert.Equal((model.Count, model.Count == Capacity), (queue.Count, queue.IsFull));
            }
        }
    }

    [Fact]
    public void TryDequeue_AnEmptyQueue_AnswersFalse() => Assert.False(Create(Capacity).TryDequeue(out _));

    // The implementation under test, empty, holding at most capacity elements.
    protected abstract TQueue Create(int capacity);

    // An enqueue three times in five, refused when the model is full, otherwise a dequeue.
    private static void Apply(Random random, TQueue queue, FifoModel model)
    {
        if (random.Next(5) < 3)
        {
            var item = random.Next();
            var accepted = model.Count < Capacity;
            Assert.Equal(accepted, queue.TryEnqueue(item));
            EnqueueIf(model, accepted, item);
            return;
        }

        Assert.Equal(model.TryDequeue(out var expected), queue.TryDequeue(out var actual));
        Assert.Equal(expected, actual);
    }

    private static void EnqueueIf(FifoModel model, bool accepted, int item)
    {
        if (accepted)
        {
            model.Enqueue(item);
        }
    }
}
