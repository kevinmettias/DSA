using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The review's deadline family, bucketed configuration: a bounded horizon, a ring of buckets, and
// amortized O(1) scheduling and taking. The laws are the heap configuration's, plus the horizon rule.
public sealed partial class BucketedDeadlineQueueTests
{
    [Fact]
    public void TryTake_TakesOnlyItemsWhoseDeadlineHasArrived()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);
        queue.Schedule("late", 3, now: 0);
        queue.Schedule("early", 1, now: 0);

        Assert.False(queue.TryTake(0, out _));
        Assert.True(queue.TryTake(1, out var early));
        Assert.Equal("early", early);
        Assert.False(queue.TryTake(2, out _));
        Assert.True(queue.TryTake(3, out var late));
        Assert.Equal("late", late);
        Assert.False(queue.TryTake(3, out _));
    }

    [Fact]
    public void Schedule_BeyondTheHorizon_Throws()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => queue.Schedule("too far", 6, now: 0));
        queue.Schedule("at the edge", 5, now: 0);
    }

    [Fact]
    public void Schedule_DeadlineBeforeNow_Throws()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => queue.Schedule("past", 1, now: 2));
    }

    [Fact]
    public void Schedule_DueAtTheCurrentMoment_IsTakenByThatMoment()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);
        queue.Schedule("now", 7, now: 7);

        Assert.True(queue.TryTake(7, out var taken));
        Assert.Equal("now", taken);
    }

    [Fact]
    public void TryTake_AfterALargeJump_TakesEveryOverdueItemInDeadlineOrder()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);
        queue.Schedule("third", 4, now: 0);
        queue.Schedule("first", 2, now: 0);
        queue.Schedule("second", 3, now: 0);

        Assert.True(queue.TryTake(100, out var first));
        Assert.Equal("first", first);
        Assert.True(queue.TryTake(100, out var second));
        Assert.Equal("second", second);
        Assert.True(queue.TryTake(100, out var third));
        Assert.Equal("third", third);
        Assert.False(queue.TryTake(100, out _));
    }

    [Fact]
    public void Schedule_EqualDeadlines_LeaveInSchedulingOrder()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);
        queue.Schedule("first", 2, now: 0);
        queue.Schedule("second", 2, now: 0);

        Assert.True(queue.TryTake(2, out var first));
        Assert.Equal("first", first);
        Assert.True(queue.TryTake(2, out var second));
        Assert.Equal("second", second);
    }

    [Fact]
    public void Count_ReflectsScheduledAndTakenItems()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);
        queue.Schedule("a", 1, now: 0);
        queue.Schedule("b", 2, now: 0);
        Assert.Equal(2, queue.Count);

        queue.TryTake(1, out _);
        Assert.Equal(1, queue.Count);
    }

    [Fact]
    public void Advance_TimeRunningBackwards_Throws()
    {
        var queue = new BucketedDeadlineQueue<string>(horizon: 5);
        queue.Schedule("a", 3, now: 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => queue.Schedule("b", 4, now: 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => queue.TryTake(1, out _));
    }

    [Fact]
    public void DeadlineQueues_ShareTheContract()
    {
        IDeadlineQueue<string>[] queues =
        [
            new DeadlineQueue<string>(),
            new BucketedDeadlineQueue<string>(horizon: 5),
        ];

        foreach (var queue in queues)
        {
            queue.Schedule("at one", 1, now: 0);
            Assert.True(queue.TryTake(1, out var taken));
            Assert.Equal("at one", taken);
            Assert.Equal(0, queue.Count);
        }
    }
}
