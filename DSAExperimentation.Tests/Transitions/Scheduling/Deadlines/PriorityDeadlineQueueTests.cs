using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The general schedule keeps its entries in the injected queue, so the queue's count is the schedule's, and an item not
// yet due stays there. The law suite holds the answers.
public sealed partial class PriorityDeadlineQueueTests
{
    [Fact]
    public void Schedule_AnItem_EntersTheInjectedQueue()
    {
        var entries = new PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>();
        var queue = new PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>(entries);

        queue.Schedule(7, deadline: 4, now: 0);

        Assert.Equal(1, entries.Count);
    }

    [Fact]
    public void TryTake_AnItemNotYetDue_LeavesIt()
    {
        var queue = new PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>(new());
        queue.Schedule(7, deadline: 4, now: 0);

        Assert.Equal((false, 1), (queue.TryTake(3, out _), queue.Count));
    }

    [Fact]
    public void Count_OfANewSchedule_IsZero() => Assert.Equal(0, new PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>>(new()).Count);

    [Fact]
    public void Constructor_AQueueAnotherScheduleFilled_Throws()
    {
        var entries = new SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>();
        new PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>>(entries).Schedule(1, 3, 0);

        Assert.Throws<ArgumentException>(() => new PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>>(entries));
    }
}
