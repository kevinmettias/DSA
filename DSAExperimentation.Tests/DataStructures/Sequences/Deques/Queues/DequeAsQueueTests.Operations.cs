using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Tests.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The deque-as-queue arm's overhead in its injected deque's operations (the review's finding 7.3):
// every queue call forwards exactly one call to the deque - enqueue to PushBack, peek to
// TryPeekFront, dequeue to TryPopFront, Count to Count - and reaches neither back read nor back pop.
public sealed partial class DequeAsQueueTests
{
    [Fact]
    public void EveryQueueCall_ForwardsOnceToTheDequesQueueSide()
    {
        var deque = new OperationCountingDeque();
        var queue = new DequeAsQueue<int, OperationCountingDeque>(deque);
        AssertCalls(deque, () => queue.Enqueue(1), nameof(IDeque<int>.PushBack));
        AssertCalls(deque, () => queue.TryPeek(out _), nameof(IDeque<int>.TryPeekFront));
        AssertCalls(deque, () => queue.TryDequeue(out _), nameof(IDeque<int>.TryPopFront));
        AssertCalls(deque, () => _ = queue.Count, nameof(IDeque<int>.Count));
    }

    private static void AssertCalls(OperationCountingDeque deque, Action action, string expected)
    {
        var before = deque.Counter.Snapshot();
        action();
        Assert.Equal(new Dictionary<string, int> { [expected] = 1 }, deque.Counter.Since(before));
    }

    // A deque over two stacks that counts the calls the queue facade makes on it.
    private sealed class OperationCountingDeque : IDeque<int>
    {
        private readonly TwoStackDeque<int> _deque = new();

        public CallCounter Counter { get; } = new();

        public int Count
        {
            get
            {
                Counter.Count(nameof(Count));
                return _deque.Count;
            }
        }

        public void PushFront(int item)
        {
            Counter.Count(nameof(PushFront));
            _deque.PushFront(item);
        }

        public void PushBack(int item)
        {
            Counter.Count(nameof(PushBack));
            _deque.PushBack(item);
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
