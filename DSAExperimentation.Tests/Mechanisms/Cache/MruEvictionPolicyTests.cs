using DSAExperimentation.Mechanisms.Cache;

namespace DSAExperimentation.Tests.Mechanisms.Cache;

// MRU's rule against the policy contract and against PolicyCache: the victim is the most recently
// used key, a read or a rewrite is a use, and the policy is the same one the cache composed.
// responsibility: allow one record's tests: the policy's own order and its composition in PolicyCache are one landing's evidence.
public sealed partial class MruEvictionPolicyTests
{
    [Fact]
    public void SelectVictim_AnEmptyPolicy_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new MruEvictionPolicy<int>().SelectVictim());

    [Fact]
    public void SelectVictim_WithNoUses_GivesUpTheNewestInsertFirst()
    {
        var policy = PolicyAfterInserting(1, 2, 3);

        Assert.Equal(3, policy.SelectVictim());
        Assert.Equal(2, policy.SelectVictim());
        Assert.Equal(1, policy.SelectVictim());
    }

    [Fact]
    public void SelectVictim_AUsedKey_BecomesTheVictim()
    {
        var policy = PolicyAfterUsing(1, 2, used: 1);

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
        var cache = CacheHolding((1, "a"), (2, "b"));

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

    private static MruEvictionPolicy<int> PolicyAfterInserting(params int[] keys)
    {
        var policy = new MruEvictionPolicy<int>();

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }

    private static MruEvictionPolicy<int> PolicyAfterUsing(int first, int second, int used)
    {
        var policy = PolicyAfterInserting(first, second);
        policy.OnAccess(used);
        return policy;
    }

    private static PolicyCache<int, string, MruEvictionPolicy<int>> CacheHolding(params (int Key, string Value)[] entries)
    {
        var cache = new PolicyCache<int, string, MruEvictionPolicy<int>>(entries.Length, new MruEvictionPolicy<int>());

        foreach (var (key, value) in entries)
        {
            cache.Set(key, value);
        }

        return cache;
    }
}
