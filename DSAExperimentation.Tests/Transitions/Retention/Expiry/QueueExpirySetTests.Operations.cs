using DSAExperimentation.Tests.Transitions.Allocation;
using DSAExperimentation.Transitions.Retention.Expiry;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The expiring set's cost in its injected deadline queue's operations (the review's finding 7.3): each
// request purges with one TryTake per lapsed or stale life plus one to stop, schedules exactly one
// life when a life starts, and never reads Count. A renewal of a lapsed or unknown key schedules
// nothing. A mutant that takes or schedules needlessly fails here with its answers unchanged.
public sealed partial class QueueExpirySetTests
{
    [Fact]
    public void Set_OnAnEmptySet_PeeksOnceAndSchedulesOnce()
    {
        var (set, lives) = CountingSet(timeToLive: 5);
        var before = lives.Counter.Snapshot();

        set.Set(1, 0);
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IDeadlineQueue<int>.TryTake)] = 1,
                [nameof(IDeadlineQueue<int>.Schedule)] = 1,
            },
            lives.Counter.Since(before));
    }

    [Fact]
    public void Set_PurgingOneLapsedLife_TakesTwiceAndSchedulesOnce()
    {
        var (set, lives) = CountingSet(timeToLive: 5);
        set.Set(1, 0);
        var before = lives.Counter.Snapshot();

        set.Set(2, 6);
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IDeadlineQueue<int>.TryTake)] = 2,
                [nameof(IDeadlineQueue<int>.Schedule)] = 1,
            },
            lives.Counter.Since(before));
    }

    [Fact]
    public void CountAlive_WithNothingLapsed_TakesOnce()
    {
        var (set, lives) = CountingSet(timeToLive: 5);
        set.Set(1, 0);
        var before = lives.Counter.Snapshot();

        Assert.Equal(1, set.CountAlive(1));
        Assert.Equal(new Dictionary<string, int> { [nameof(IDeadlineQueue<int>.TryTake)] = 1 }, lives.Counter.Since(before));
    }

    [Fact]
    public void TryRenew_UnknownKey_TakesOnceAndSchedulesNothing()
    {
        var (set, lives) = CountingSet(timeToLive: 5);
        var before = lives.Counter.Snapshot();

        Assert.False(set.TryRenew(1, 0));
        Assert.Equal(new Dictionary<string, int> { [nameof(IDeadlineQueue<int>.TryTake)] = 1 }, lives.Counter.Since(before));
    }

    [Fact]
    public void TryRenew_LiveKey_TakesOnceAndSchedulesOnce()
    {
        var (set, lives) = CountingSet(timeToLive: 5);
        set.Set(1, 0);
        var before = lives.Counter.Snapshot();

        Assert.True(set.TryRenew(1, 3));
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IDeadlineQueue<int>.TryTake)] = 1,
                [nameof(IDeadlineQueue<int>.Schedule)] = 1,
            },
            lives.Counter.Since(before));
    }

    [Fact]
    public void TryRenew_LapsedKey_TakesTwiceAndSchedulesNothing()
    {
        var (set, lives) = CountingSet(timeToLive: 5);
        set.Set(1, 0);
        var before = lives.Counter.Snapshot();

        Assert.False(set.TryRenew(1, 5));
        Assert.Equal(new Dictionary<string, int> { [nameof(IDeadlineQueue<int>.TryTake)] = 2 }, lives.Counter.Since(before));
    }

    private static (QueueExpirySet<int, CountingDeadlineQueue> Set, CountingDeadlineQueue Lives) CountingSet(int timeToLive)
    {
        var lives = new CountingDeadlineQueue();

        return (new QueueExpirySet<int, CountingDeadlineQueue>(timeToLive, lives), lives);
    }

    // A binary-heap deadline queue that counts the calls the expiring set makes on it.
    private sealed class CountingDeadlineQueue : IDeadlineQueue<int>
    {
        private readonly DeadlineQueue<int> _queue = new();

        public CallCounter Counter { get; } = new();

        public int Count
        {
            get
            {
                Counter.Count(nameof(Count));
                return _queue.Count;
            }
        }

        public void Schedule(int item, int deadline, int now)
        {
            Counter.Count(nameof(Schedule));
            _queue.Schedule(item, deadline, now);
        }

        public bool TryTake(int now, out int item)
        {
            Counter.Count(nameof(TryTake));
            return _queue.TryTake(now, out item);
        }
    }
}
