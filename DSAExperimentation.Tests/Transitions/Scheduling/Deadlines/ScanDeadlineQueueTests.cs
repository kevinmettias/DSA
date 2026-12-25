using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The scanned list takes the earliest deadline wherever it sits, the first scheduled among equals, and leaves items
// not yet due. The law suite holds the rest.
public sealed partial class ScanDeadlineQueueTests
{
    [Fact]
    public void TryTake_TheEarliestInTheMiddle_TakesIt()
    {
        var queue = new ScanDeadlineQueue<int>();
        queue.Schedule(1, deadline: 9, now: 0);
        queue.Schedule(2, deadline: 3, now: 0);
        queue.Schedule(3, deadline: 5, now: 0);

        queue.TryTake(9, out var first);

        Assert.Equal(2, first);
    }

    [Fact]
    public void TryTake_NothingDue_IsFalse()
    {
        var queue = new ScanDeadlineQueue<int>();
        queue.Schedule(1, deadline: 9, now: 0);

        Assert.False(queue.TryTake(8, out _));
    }

    [Fact]
    public void Count_AfterASchedule_IsOne()
    {
        var queue = new ScanDeadlineQueue<int>();

        queue.Schedule(1, deadline: 2, now: 0);

        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void Schedule_AnItemDueNow_IsTakenAtOnce()
    {
        var queue = new ScanDeadlineQueue<int>();

        queue.Schedule(4, deadline: 3, now: 3);

        Assert.True(queue.TryTake(3, out _));
    }
}
