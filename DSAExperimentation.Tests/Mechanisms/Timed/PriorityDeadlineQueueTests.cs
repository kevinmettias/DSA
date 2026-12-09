using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Tests.Mechanisms.Timed;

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
}
