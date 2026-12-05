using DSAExperimentation.Mechanisms.ExpiringSet;

namespace DSAExperimentation.Tests.Mechanisms.ExpiringSet;

// The review's expiration family: one set relation over two mechanisms - the FIFO of lives and the
// deadline-queue TTL map. The identical script must answer the same on both.
public sealed partial class ExpiringSetContractTests
{
    [Fact]
    public void EditScript_AnswersTheSameOnBothConfigurations()
    {
        IExpiringSet<string>[] sets = [new ExpiringSet<string>(5), new TtlSet<string>(5)];

        foreach (var set in sets)
        {
            set.Set("a", now: 0);
            Assert.True(set.TryRenew("a", 3));
            Assert.Equal(1, set.CountAlive(4));
            Assert.Equal(1, set.CountAlive(7));
            Assert.Equal(0, set.CountAlive(8));
            Assert.False(set.TryRenew("a", 8));

            set.Set("b", 8);
            set.Set("c", 8);
            Assert.Equal(2, set.CountAlive(12));
            Assert.Equal(0, set.CountAlive(13));
        }
    }

    [Fact]
    public void Renewal_RestartsTheLifeOnBothConfigurations()
    {
        IExpiringSet<int>[] sets = [new ExpiringSet<int>(4), new TtlSet<int>(4)];

        foreach (var set in sets)
        {
            set.Set(7, now: 0);
            Assert.True(set.TryRenew(7, 2));
            Assert.Equal(1, set.CountAlive(5));
            Assert.Equal(0, set.CountAlive(6));
        }
    }

    [Fact]
    public void TimeRunningBackwards_ThrowsOnBothConfigurations()
    {
        IExpiringSet<int>[] sets = [new ExpiringSet<int>(4), new TtlSet<int>(4)];

        foreach (var set in sets)
        {
            set.Set(1, now: 3);
            Assert.Throws<ArgumentOutOfRangeException>(() => set.Set(2, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => set.CountAlive(2));
        }
    }
}
