using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Tests.Transitions.Allocation;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The general schedule's cost in its injected queue's operations (the review's finding 7.3): each request
// makes a bounded number of calls on the queue it composes - a schedule pushes once, a take peeks
// once and pops only when an item is due, and an empty take peeks once - and no other call. The
// bounds are reached, so a mutant that peeks or pops extra times, or re-inserts a taken item, fails
// here even when its answers stay right.
public sealed partial class PriorityDeadlineQueueTests
{
    [Fact]
    public void Schedule_PerItem_PushesTheQueueOnce()
    {
        var (queue, entries) = ScheduleOverCountingQueue();

        for (var item = 0; item < 100; item++)
        {
            var before = entries.Counter.Snapshot();
            queue.Schedule(item, deadline: item, now: 0);
            Assert.Equal(new Dictionary<string, int> { [nameof(IPriorityQueue<DeadlineEntry<int>, DeadlineOrder<int>>.Push)] = 1 }, entries.Counter.Since(before));
        }
    }

    [Fact]
    public void TryTake_BeforeTheDeadline_PeeksTheQueueOnce()
    {
        var (queue, entries) = ScheduleOverCountingQueue();
        queue.Schedule(7, deadline: 5, now: 0);
        var before = entries.Counter.Snapshot();

        Assert.False(queue.TryTake(4, out _));
        Assert.Equal(new Dictionary<string, int> { [nameof(IPriorityQueue<DeadlineEntry<int>, DeadlineOrder<int>>.TryPeek)] = 1 }, entries.Counter.Since(before));
    }

    [Fact]
    public void TryTake_AtTheDeadline_PeeksAndPopsOnce()
    {
        var (queue, entries) = ScheduleOverCountingQueue();
        queue.Schedule(7, deadline: 5, now: 0);
        var before = entries.Counter.Snapshot();

        Assert.True(queue.TryTake(5, out var taken));
        Assert.Equal(7, taken);
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IPriorityQueue<DeadlineEntry<int>, DeadlineOrder<int>>.TryPeek)] = 1,
                [nameof(IPriorityQueue<DeadlineEntry<int>, DeadlineOrder<int>>.TryPop)] = 1,
            },
            entries.Counter.Since(before));
    }

    [Fact]
    public void TryTake_OnAnEmptySchedule_PeeksTheQueueOnce()
    {
        var (queue, entries) = ScheduleOverCountingQueue();
        var before = entries.Counter.Snapshot();

        Assert.False(queue.TryTake(0, out _));
        Assert.Equal(new Dictionary<string, int> { [nameof(IPriorityQueue<DeadlineEntry<int>, DeadlineOrder<int>>.TryPeek)] = 1 }, entries.Counter.Since(before));
    }

    private static (PriorityDeadlineQueue<int, CountingQueue> Queue, CountingQueue Entries) ScheduleOverCountingQueue()
    {
        var entries = new CountingQueue();

        return (new PriorityDeadlineQueue<int, CountingQueue>(entries), entries);
    }

    // A binary heap that counts the calls made on it through the queue's interface.
    private sealed class CountingQueue : IPriorityQueue<DeadlineEntry<int>, DeadlineOrder<int>>
    {
        private readonly Heap<DeadlineEntry<int>, DeadlineOrder<int>> _heap = new();

        public CallCounter Counter { get; } = new();

        public int Count => _heap.Count;

        public void Push(DeadlineEntry<int> item)
        {
            Counter.Count(nameof(Push));
            _heap.Push(item);
        }

        public bool TryPeek(out DeadlineEntry<int> item)
        {
            Counter.Count(nameof(TryPeek));
            return _heap.TryPeek(out item);
        }

        public bool TryPop(out DeadlineEntry<int> item)
        {
            Counter.Count(nameof(TryPop));
            return _heap.TryPop(out item);
        }
    }
}
