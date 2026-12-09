using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Tests.Mechanisms.Timed;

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

    private static QueueExpirySet<int, DeadlineQueue<int>> Create() => new(5, new());
}
