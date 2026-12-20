using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.Tests.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The cap's cost in its injected deque's operations (the review's finding 7.2 and 7.3): each push
// reads Count once and makes the one push call, a refused push reads Count once and pushes nothing,
// and peeks, pops and the wrapper's Count and IsFull make one call of their own. This is the
// wrapping cap's overhead that BoundedDeque avoids by deriving the bound into the buffer.
public sealed partial class CappedDequeTests
{
    [Fact]
    public void TryPushBack_UnderCapacity_ReadsCountOnceAndPushesOnce()
    {
        var (deque, items) = CreateCountingDeque(capacity: 2);
        var before = items.Counter.Snapshot();

        Assert.True(deque.TryPushBack(1));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IDeque<int>.Count)] = 1,
                [nameof(IDeque<int>.PushBack)] = 1,
            },
            items.Counter.Since(before));
    }

    [Fact]
    public void TryPushFront_UnderCapacity_ReadsCountOnceAndPushesOnce()
    {
        var (deque, items) = CreateCountingDeque(capacity: 2);
        var before = items.Counter.Snapshot();

        Assert.True(deque.TryPushFront(1));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IDeque<int>.Count)] = 1,
                [nameof(IDeque<int>.PushFront)] = 1,
            },
            items.Counter.Since(before));
    }

    [Fact]
    public void TryPush_AtCapacity_ReadsCountOnceAndPushesNothing()
    {
        var (deque, items) = CreateCountingDeque(capacity: 1);
        deque.TryPushBack(1);
        var before = items.Counter.Snapshot();

        Assert.False(deque.TryPushBack(2));
        Assert.Equal(new Dictionary<string, int> { [nameof(IDeque<int>.Count)] = 1 }, items.Counter.Since(before));
    }

    [Fact]
    public void PeeksPopsAndWrapperState_MakeOneCallOnTheDeque()
    {
        var (deque, items) = CreateCountingDeque(capacity: 2);
        deque.TryPushBack(1);
        deque.TryPushBack(2);

        AssertCalls(items, () => deque.TryPeekFront(out _), nameof(IDeque<int>.TryPeekFront));
        AssertCalls(items, () => deque.TryPeekBack(out _), nameof(IDeque<int>.TryPeekBack));
        AssertCalls(items, () => deque.TryPopFront(out _), nameof(IDeque<int>.TryPopFront));
        AssertCalls(items, () => deque.TryPopBack(out _), nameof(IDeque<int>.TryPopBack));
        AssertCalls(items, () => _ = deque.Count, nameof(IDeque<int>.Count));
        AssertCalls(items, () => _ = deque.IsFull, nameof(IDeque<int>.Count));
    }

    private static void AssertCalls(OperationCountingDeque items, Action action, string expected)
    {
        var before = items.Counter.Snapshot();
        action();
        Assert.Equal(new Dictionary<string, int> { [expected] = 1 }, items.Counter.Since(before));
    }

    private static (CappedDeque<int, OperationCountingDeque> Deque, OperationCountingDeque Items) CreateCountingDeque(int capacity)
    {
        var items = new OperationCountingDeque();

        return (new CappedDeque<int, OperationCountingDeque>(capacity, items), items);
    }

    // A deque over two stacks that counts the calls the cap makes on it.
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
