using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Tests.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The bounded-deque-as-bounded-queue arm's overhead in its injected deque's operations (the
// review's finding 7.3): every bounded-queue call forwards exactly one call to the deque -
// enqueue to TryPushBack, peek to TryPeekFront, dequeue to TryPopFront, Count to Count, IsFull to
// IsFull - and reaches neither the front push nor the back pop.
public sealed partial class BoundedDequeAsBoundedQueueTests
{
    [Fact]
    public void EveryQueueCall_ForwardsOnceToTheDequesQueueSide()
    {
        var deque = new OperationCountingBoundedDeque(capacity: 2);
        var queue = new BoundedDequeAsBoundedQueue<int, OperationCountingBoundedDeque>(deque);
        AssertCalls(deque, () => queue.TryEnqueue(1), nameof(IBoundedDeque<int>.TryPushBack));
        AssertCalls(deque, () => queue.TryPeek(out _), nameof(IBoundedDeque<int>.TryPeekFront));
        AssertCalls(deque, () => queue.TryDequeue(out _), nameof(IBoundedDeque<int>.TryPopFront));
        AssertCalls(deque, () => _ = queue.Count, nameof(IBoundedDeque<int>.Count));
        AssertCalls(deque, () => _ = queue.IsFull, nameof(IBoundedDeque<int>.IsFull));
    }

    private static void AssertCalls(OperationCountingBoundedDeque deque, Action action, string expected)
    {
        var before = deque.Counter.Snapshot();
        action();
        Assert.Equal(new Dictionary<string, int> { [expected] = 1 }, deque.Counter.Since(before));
    }

    // A bounded deque that counts the calls the queue facade makes on it.
    private sealed class OperationCountingBoundedDeque(int capacity) : IBoundedDeque<int>
    {
        private readonly BoundedDeque<int> _deque = new(capacity);

        public CallCounter Counter { get; } = new();

        public int Count
        {
            get
            {
                Counter.Count(nameof(Count));
                return _deque.Count;
            }
        }

        public bool IsFull
        {
            get
            {
                Counter.Count(nameof(IsFull));
                return _deque.IsFull;
            }
        }

        public bool TryPushFront(int item)
        {
            Counter.Count(nameof(TryPushFront));
            return _deque.TryPushFront(item);
        }

        public bool TryPushBack(int item)
        {
            Counter.Count(nameof(TryPushBack));
            return _deque.TryPushBack(item);
        }

        public bool TryPeekFront(out int item)
        {
            Counter.Count(nameof(TryPeekFront));
            return _deque.TryPeekFront(out item);
        }

        public bool TryPeekBack(out int item)
        {
            Counter.Count(nameof(TryPeekBack));
            return _deque.TryPeekBack(out item);
        }

        public bool TryPopFront(out int item)
        {
            Counter.Count(nameof(TryPopFront));
            return _deque.TryPopFront(out item);
        }

        public bool TryPopBack(out int item)
        {
            Counter.Count(nameof(TryPopBack));
            return _deque.TryPopBack(out item);
        }
    }
}
