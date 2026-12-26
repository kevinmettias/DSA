using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// A read-through cache hits a key it still holds and loads the rest; under least-recently-used eviction a key that
// left is a miss again, and the load is called only on misses.
public sealed partial class CacheReadingsTests
{
    [Fact]
    public void HitsOf_ARepeatedKey_HitsEveryRequestAfterTheFirst() =>
        Assert.Equal(3, CacheReadings.HitsOf<LruCache<int, int>, int, int>(new LruCache<int, int>(2), [5, 5, 5, 5], key => key));

    [Fact]
    public void HitsOf_AKeyEvictedByRecency_MissesAgain() =>
        Assert.Equal(1, CacheReadings.HitsOf<ScanCache<int, int, long, LastUse>, int, int>(new ScanCache<int, int, long, LastUse>(2), [1, 2, 1, 3, 2, 1], key => key));

    [Fact]
    public void HitsOf_EveryMiss_LoadsOnce()
    {
        var loads = 0;

        CacheReadings.HitsOf<LruCache<int, int>, int, int>(new LruCache<int, int>(2), [1, 2, 1, 3], key => loads++);

        Assert.Equal(3, loads);
    }

    [Fact]
    public void MostHits_ShortTraces_IsTheBestOfEveryWayToEvict()
    {
        var random = new Random(9);

        for (var trial = 0; trial < 300; trial++)
        {
            int[] trace = [.. Enumerable.Range(0, 9).Select(_ => random.Next(5))];
            var capacity = random.Next(1, 4);

            Assert.Equal(Best(trace, 0, [], capacity), CacheReadings.MostHits(trace, capacity));
        }

        static int Best(int[] trace, int now, HashSet<int> held, int capacity)
        {
            if (now == trace.Length)
            {
                return 0;
            }

            var key = trace[now];

            if (held.Contains(key))
            {
                return 1 + Best(trace, now + 1, held, capacity);
            }

            return held.Count < capacity
                ? Best(trace, now + 1, [.. held, key], capacity)
                : held.Max(victim => Best(trace, now + 1, [.. held.Where(other => other != victim), key], capacity));
        }
    }

    [Fact]
    public void MostHits_NoRoomOrNoTrace_IsRefusedOrZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CacheReadings.MostHits([1], 0));
        Assert.Equal(0, CacheReadings.MostHits(Array.Empty<int>(), 3));
    }
}
