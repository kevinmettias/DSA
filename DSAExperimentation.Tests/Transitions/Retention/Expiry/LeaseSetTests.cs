using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The review's lease configuration: one holder per key, a fixed lease length, renewal while held and
// release before the end. It composes the TTL cache, so the laws are the cache's plus exclusivity.
public sealed partial class LeaseSetTests
{
    [Fact]
    public void TryAcquire_OneHolderAtATime()
    {
        var leases = new LeaseSet<string>(5);
        Assert.True(leases.TryAcquire("lock", now: 0));
        Assert.False(leases.TryAcquire("lock", now: 1));
        Assert.True(leases.IsHeld("lock", 1));
        Assert.Equal(1, leases.CountHeld(1));
    }

    [Fact]
    public void Lease_LapsesOneLeaseLengthAfterAcquisition()
    {
        var leases = new LeaseSet<string>(5);
        leases.TryAcquire("lock", now: 0);

        Assert.True(leases.IsHeld("lock", 4));
        Assert.False(leases.IsHeld("lock", 5));
        Assert.True(leases.TryAcquire("lock", 5));
    }

    [Fact]
    public void TryRenew_RestartsOnlyALiveLease()
    {
        var leases = new LeaseSet<string>(5);
        leases.TryAcquire("lock", now: 0);

        Assert.True(leases.TryRenew("lock", 3));
        Assert.True(leases.IsHeld("lock", 7));
        Assert.False(leases.IsHeld("lock", 8));
        Assert.False(leases.TryRenew("lock", 8));
    }

    [Fact]
    public void Release_FreesTheKeyEarly()
    {
        var leases = new LeaseSet<string>(5);
        leases.TryAcquire("lock", now: 0);

        Assert.True(leases.Release("lock"));
        Assert.False(leases.Release("lock"));
        Assert.False(leases.IsHeld("lock", 1));
        Assert.True(leases.TryAcquire("lock", 1));
    }

    [Fact]
    public void TimeRunningBackwards_Throws()
    {
        var leases = new LeaseSet<string>(5);
        leases.TryAcquire("lock", now: 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => leases.TryAcquire("other", 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => leases.IsHeld("lock", 2));
    }

    [Fact]
    public void Constructor_LeaseLengthBelowOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new LeaseSet<string>(0));
}
