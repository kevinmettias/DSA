using DSAExperimentation.Transitions.Retention.Expiry;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The queue-backed expiring set's own edges, over the binary-heap deadline queue: a renewed key outlives its first life,
// a lapsed key cannot be renewed, and a key set again after lapsing lives again. The law suite holds the rest.
public sealed partial class QueueExpirySetTests
{
    [Fact]
    public void TryRenew_ALiveKey_OutlivesItsFirstLife()
    {
        var set = Create();
        set.Set(1, 0);
        set.TryRenew(1, 3);

        Assert.Equal(1, set.CountAlive(6));
    }

    [Fact]
    public void TryRenew_ALapsedKey_IsFalse()
    {
        var set = Create();
        set.Set(1, 0);

        Assert.False(set.TryRenew(1, 5));
    }

    [Fact]
    public void Set_AKeyAfterItLapsed_LivesAgain()
    {
        var set = Create();
        set.Set(1, 0);
        set.Set(1, 7);

        Assert.Equal(1, set.CountAlive(9));
    }

    [Fact]
    public void CountAlive_AtTheMomentALifeEnds_LetsItGo()
    {
        var set = Create();
        set.Set(1, 0);

        Assert.Equal(0, set.CountAlive(5));
    }

    [Fact]
    public void Set_ADeadlineTheQueueRefuses_LeavesTheSetUnchanged()
    {
        var set = new QueueExpirySet<int, BucketedDeadlineQueue<int>>(5, new(2));

        Assert.Throws<ArgumentOutOfRangeException>(() => set.Set(1, 0));
        Assert.Equal(0, set.CountAlive(0));
    }

    [Fact]
    public void Constructor_AQueueHoldingALife_Throws()
    {
        var lives = new DeadlineQueue<int>();
        lives.Schedule(1, 3, 0);

        Assert.Throws<ArgumentException>(() => new QueueExpirySet<int, DeadlineQueue<int>>(5, lives));
    }

    private static QueueExpirySet<int, DeadlineQueue<int>> Create() => new(5, new());
}
