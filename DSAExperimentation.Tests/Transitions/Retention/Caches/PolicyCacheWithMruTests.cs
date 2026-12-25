using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// MRU composed into PolicyCache: the most recently used entry is the one given up, a read or a
// rewrite counting as a use. Its own class, a distinct responsibility from the policy's own order.
public sealed partial class PolicyCacheWithMruTests
{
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
