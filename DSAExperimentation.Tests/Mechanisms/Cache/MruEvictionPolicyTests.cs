using DSAExperimentation.Mechanisms.Cache;

namespace DSAExperimentation.Tests.Mechanisms.Cache;

// MRU's rule against the policy contract and against PolicyCache: the victim is the most recently
// used key, a read or a rewrite is a use, and the policy is the same one the cache composed.
public sealed partial class MruEvictionPolicyTests
{
    [Fact]
    public void SelectVictim_AnEmptyPolicy_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new MruEvictionPolicy<int>().SelectVictim());

    [Fact]
    public void SelectVictim_WithNoUses_GivesUpTheNewestInsertFirst()
    {
        var policy = new MruEvictionPolicy<int>();
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnInsert(3);

        Assert.Equal(3, policy.SelectVictim());
        Assert.Equal(2, policy.SelectVictim());
        Assert.Equal(1, policy.SelectVictim());
    }

    [Fact]
    public void SelectVictim_AUsedKey_BecomesTheVictim()
    {
        var policy = new MruEvictionPolicy<int>();
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnAccess(1);

        Assert.Equal(1, policy.SelectVictim());
        Assert.Equal(2, policy.SelectVictim());
    }

    [Fact]
    public void SelectVictim_AKeyThePolicyNeverSaw_ChangesNothing()
    {
        var policy = new MruEvictionPolicy<int>();
        policy.OnInsert(1);
        policy.OnAccess(99);

        Assert.Equal(1, policy.SelectVictim());
    }

    [Fact]
    public void PolicyCache_Full_EvictsTheMostRecentlyReadEntry()
    {
        var cache = new PolicyCache<int, string, MruEvictionPolicy<int>>(2, new MruEvictionPolicy<int>());
        cache.Set(1, "a");
        cache.Set(2, "b");

        Assert.True(cache.TryGetValue(1, out _));
        cache.Set(3, "c");

        Assert.False(cache.TryGetValue(1, out _));
        Assert.True(cache.TryGetValue(2, out _));
        Assert.True(cache.TryGetValue(3, out _));
    }

    [Fact]
    public void PolicyCache_RewritingAnEntry_CountsAsItsUse()
    {
        var cache = new PolicyCache<int, string, MruEvictionPolicy<int>>(2, new MruEvictionPolicy<int>());
        cache.Set(1, "a");
        cache.Set(2, "b");

        cache.Set(1, "a2");
        cache.Set(3, "c");

        Assert.False(cache.TryGetValue(1, out _));
        Assert.Equal(2, cache.Count);
    }
}
