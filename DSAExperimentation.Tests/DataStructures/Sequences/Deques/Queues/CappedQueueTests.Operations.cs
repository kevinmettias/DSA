using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Tests.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The cap's cost in its injected queue's operations (the review's finding 7.2 and 7.3): each
// enqueue reads Count once and makes the one enqueue call, a refused enqueue reads Count once and
// enqueues nothing, and peek, dequeue and the wrapper's Count and IsFull make one call of their
// own. This is the wrapping cap's overhead that BoundedQueue avoids by deriving the bound into the
// buffer.
public sealed partial class CappedQueueTests
{
    [Fact]
    public void TryEnqueue_UnderCapacity_ReadsCountOnceAndEnqueuesOnce()
    {
        var (queue, items) = CreateCountingQueue(capacity: 2);
        var before = items.Counter.Snapshot();

        Assert.True(queue.TryEnqueue(1));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IQueue<int>.Count)] = 1,
                [nameof(IQueue<int>.Enqueue)] = 1,
            },
            items.Counter.Since(before));
    }

    [Fact]
    public void TryEnqueue_AtCapacity_ReadsCountOnceAndEnqueuesNothing()
    {
        var (queue, items) = CreateCountingQueue(capacity: 1);
        queue.TryEnqueue(1);
        var before = items.Counter.Snapshot();

        Assert.False(queue.TryEnqueue(2));
        Assert.Equal(new Dictionary<string, int> { [nameof(IQueue<int>.Count)] = 1 }, items.Counter.Since(before));
    }

    [Fact]
    public void AttemptsAndWrapperState_MakeOneCallOnTheQueue()
    {
        var (queue, items) = CreateCountingQueue(capacity: 2);
        queue.TryEnqueue(1);

        AssertCalls(items, () => queue.TryPeek(out _), nameof(IQueue<int>.TryPeek));
        AssertCalls(items, () => queue.TryDequeue(out _), nameof(IQueue<int>.TryDequeue));
        AssertCalls(items, () => _ = queue.Count, nameof(IQueue<int>.Count));
        AssertCalls(items, () => _ = queue.IsFull, nameof(IQueue<int>.Count));
    }

    private static void AssertCalls(OperationCountingQueue items, Action action, string expected)
    {
        var before = items.Counter.Snapshot();
        action();
        Assert.Equal(new Dictionary<string, int> { [expected] = 1 }, items.Counter.Since(before));
    }

    private static (CappedQueue<int, OperationCountingQueue> Queue, OperationCountingQueue Items) CreateCountingQueue(int capacity)
    {
        var items = new OperationCountingQueue();

        return (new CappedQueue<int, OperationCountingQueue>(capacity, items), items);
    }

    // A linked queue that counts the calls the cap makes on it.
    private sealed class OperationCountingQueue : IQueue<int>
    {
        private readonly LinkedQueue<int> _queue = new();

        public CallCounter Counter { get; } = new();

        public int Count
        {
            get
            {
                Counter.Count(nameof(Count));
                return _queue.Count;
            }
        }

        public void Enqueue(int item)
        {
            Counter.Count(nameof(Enqueue));
            _queue.Enqueue(item);
        }

        public bool TryPeek(out int item)
        {
            Counter.Count(nameof(TryPeek));
            return _queue.TryPeek(out item);
        }

        public bool TryDequeue(out int item)
        {
            Counter.Count(nameof(TryDequeue));
            return _queue.TryDequeue(out item);
        }
    }
}
