using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The scanned arrays fill their slots in order and then reuse the least used one, the least recent among equals, so
// the cases evict from the middle of the arrays; a set of a held key replaces its value in place and counts a use. The
// contract suite holds the rest.
public sealed partial class ScanLfuCacheTests
{
    [Fact]
    public void Set_AFullCache_ReplacesTheLeastUsedSlotWhereverItIs()
    {
        var cache = Filled(0, 1, 2);
        cache.TryGetValue(0, out _);
        cache.TryGetValue(2, out _);

        cache.Set(9, 9);

        Assert.Equal((false, true), (cache.TryGetValue(1, out _), cache.TryGetValue(9, out _)));
    }

    [Fact]
    public void Set_AHeldKey_ReplacesItsValueWithoutGrowing()
    {
        var cache = Filled(0, 1);

        cache.Set(1, 7);

        Assert.True(cache.TryGetValue(1, out var value));
        Assert.Equal((7, 2), (value, cache.Count));
    }

    [Fact]
    public void TryGetValue_AKeyNeverSet_IsFalse() => Assert.False(Filled(0).TryGetValue(5, out _));

    [Fact]
    public void Count_IsTheKeysHeld() => Assert.Equal(2, Filled(4, 8).Count);

    [Fact]
    public void ScanLfuCache_ACapacityBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new ScanLfuCache<int, int>(0));

    private static ScanLfuCache<int, int> Filled(params int[] keys)
    {
        var cache = new ScanLfuCache<int, int>(3);

        foreach (var key in keys)
        {
            cache.Set(key, key);
        }

        return cache;
    }
}
