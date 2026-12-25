using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The review's deadline family, heap configuration: arbitrary per-item deadlines, taken earliest due
// first, with time passed in by the caller.
public sealed partial class DeadlineQueueTests
{
    [Fact]
    public void TryTake_TakesOnlyItemsWhoseDeadlineHasArrived()
    {
        var queue = new DeadlineQueue<string>();
        queue.Schedule("late", 10, now: 0);
        queue.Schedule("early", 5, now: 0);

        Assert.False(queue.TryTake(4, out _));
        Assert.True(queue.TryTake(5, out var early));
        Assert.Equal("early", early);
        Assert.False(queue.TryTake(9, out _));
        Assert.True(queue.TryTake(10, out var late));
        Assert.Equal("late", late);
        Assert.False(queue.TryTake(10, out _));
    }

    [Fact]
    public void TryTake_EqualDeadlines_LeaveInSchedulingOrder()
    {
        var queue = new DeadlineQueue<string>();
        queue.Schedule("first", 5, now: 0);
        queue.Schedule("second", 5, now: 0);

        Assert.True(queue.TryTake(5, out var first));
        Assert.Equal("first", first);
        Assert.True(queue.TryTake(5, out var second));
        Assert.Equal("second", second);
    }

    [Fact]
    public void Schedule_DeadlineInThePast_IsDueImmediately()
    {
        var queue = new DeadlineQueue<string>();
        queue.Schedule("overdue", 1, now: 5);

        Assert.True(queue.TryTake(5, out var taken));
        Assert.Equal("overdue", taken);
    }

    [Fact]
    public void Count_ReflectsScheduledAndTakenItems()
    {
        var queue = new DeadlineQueue<string>();
        queue.Schedule("a", 1, now: 0);
        queue.Schedule("b", 2, now: 0);
        Assert.Equal(2, queue.Count);

        queue.TryTake(1, out _);
        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void Advance_TimeRunningBackwards_Throws()
    {
        var queue = new DeadlineQueue<string>();
        queue.Schedule("a", 5, now: 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => queue.Schedule("b", 6, now: 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => queue.TryTake(2, out _));
    }
}
