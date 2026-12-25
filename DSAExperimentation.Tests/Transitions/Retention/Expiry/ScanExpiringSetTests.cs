using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The scanned list keeps one entry per key and drops ended lives only when counting. The law suite holds the answers.
public sealed partial class ScanExpiringSetTests
{
    private const int TimeToLive = 4;

    [Fact]
    public void Set_AKeyAlreadyAlive_KeepsOneEntry()
    {
        var set = new ScanExpiringSet<int>(TimeToLive);
        set.Set(1, now: 0);

        set.Set(1, now: 2);

        Assert.Equal(1, set.CountAlive(2));
    }

    [Fact]
    public void TryRenew_AnEndedLife_IsFalse()
    {
        var set = new ScanExpiringSet<int>(TimeToLive);
        set.Set(1, now: 0);

        Assert.False(set.TryRenew(1, TimeToLive));
    }

    [Fact]
    public void CountAlive_AfterLivesEnd_CountsOnlyTheLiving()
    {
        var set = new ScanExpiringSet<int>(TimeToLive);
        set.Set(1, now: 0);
        set.Set(2, now: 3);

        Assert.Equal(1, set.CountAlive(TimeToLive));
    }

    [Fact]
    public void ScanExpiringSet_ALifetimeBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new ScanExpiringSet<int>(0));
}
