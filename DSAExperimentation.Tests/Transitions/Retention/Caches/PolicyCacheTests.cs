using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The review's cache composition: the cache owns storage and capacity, the policy owns the eviction
// choice. FIFO makes the policy's effect observable without depending on LRU/LFU machinery.
public sealed partial class PolicyCacheTests
{
    [Fact]
    public void Set_BeyondCapacity_EvictsTheEarliestInsertedKey()
    {
        var cache = new PolicyCache<string, int, FifoEvictionPolicy<string>>(2, new FifoEvictionPolicy<string>());
        cache.Set("a", 1);
        cache.Set("b", 2);
        cache.Set("c", 3);

        Assert.Equal(2, cache.Count);
        Assert.False(cache.TryGetValue("a", out _));
        Assert.True(cache.TryGetValue("b", out _));
        Assert.True(cache.TryGetValue("c", out _));
    }

    [Fact]
    public void TryGetValue_DoesNotChangeFifoOrder()
    {
        var cache = new PolicyCache<string, int, FifoEvictionPolicy<string>>(2, new FifoEvictionPolicy<string>());
        cache.Set("a", 1);
        cache.Set("b", 2);
        cache.TryGetValue("a", out _);

        cache.Set("c", 3);

        Assert.False(cache.TryGetValue("a", out _));
        Assert.True(cache.TryGetValue("b", out _));
    }

    [Fact]
    public void Set_ExistingKey_ReplacesWithoutEvicting()
    {
        var cache = new PolicyCache<string, int, FifoEvictionPolicy<string>>(2, new FifoEvictionPolicy<string>());
        cache.Set("a", 1);
        cache.Set("b", 2);

        cache.Set("a", 10);

        Assert.Equal(2, cache.Count);
        Assert.True(cache.TryGetValue("a", out var value));
        Assert.Equal(10, value);
        Assert.True(cache.TryGetValue("b", out _));
    }

    [Fact]
    public void TryGetValue_MissingKey_AnswersFalseAndDoesNotEvict()
    {
        var cache = new PolicyCache<string, int, FifoEvictionPolicy<string>>(1, new FifoEvictionPolicy<string>());
        cache.Set("a", 1);

        Assert.False(cache.TryGetValue("missing", out var value));
        Assert.Equal(0, value);
        Assert.Equal(1, cache.Count);
    }

    [Fact]
    public void Constructor_CapacityBelowOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new PolicyCache<string, int, FifoEvictionPolicy<string>>(0, new FifoEvictionPolicy<string>()));
}
