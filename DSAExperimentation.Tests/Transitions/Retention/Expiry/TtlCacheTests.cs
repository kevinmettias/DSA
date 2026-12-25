using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The review's expiration family, the TTL map: a value lapses a fixed time after its key was set, and
// a renewal restarts the life. Time is passed in by the caller.
public sealed partial class TtlCacheTests
{
    [Fact]
    public void TryGetValue_BeforeTheEnd_ReadsTheValue()
    {
        var cache = CacheWith("a", 1, now: 0);

        Assert.True(cache.TryGetValue("a", 4, out var alive));
        Assert.Equal(1, alive);
    }

    [Fact]
    public void TryGetValue_AfterTheEnd_AnswersFalse()
    {
        var cache = CacheWith("a", 1, now: 0);

        Assert.False(cache.TryGetValue("a", 5, out var lapsed));
        Assert.Equal(0, lapsed);
    }

    [Fact]
    public void Set_Again_RestartsTheLife()
    {
        var cache = RewrittenCache();

        Assert.True(cache.TryGetValue("a", 5, out var renewed));
        Assert.Equal(2, renewed);
        Assert.True(cache.TryGetValue("a", 7, out _));
        Assert.False(cache.TryGetValue("a", 8, out _));
    }

    [Fact]
    public void Count_CountsTheLivingEntries()
    {
        var cache = TwoLifeCache();

        Assert.Equal(2, cache.Count(4));
        Assert.Equal(1, cache.Count(5));
    }

    [Fact]
    public void Count_ForgetsTheLapsedEntries()
    {
        var cache = TwoLifeCache();

        Assert.True(cache.TryGetValue("late", 5, out _));
        Assert.False(cache.TryGetValue("early", 5, out _));
        Assert.Equal(0, cache.Count(9));
    }

    [Fact]
    public void TryGetValue_UnknownKey_AnswersFalse()
    {
        var cache = new TtlCache<string, int>(5);

        Assert.False(cache.TryGetValue("missing", 0, out _));
    }

    [Fact]
    public void TimeRunningBackwards_Throws()
    {
        var cache = new TtlCache<string, int>(5);
        cache.Set("a", 1, now: 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => cache.Set("b", 2, now: 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => cache.TryGetValue("a", 2, out _));
    }

    [Fact]
    public void Constructor_TimeToLiveBelowOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new TtlCache<string, int>(0));

    [Fact]
    public void Purge_ReportsHowManyItForgot()
    {
        var cache = TwoKeyCache();

        Assert.Equal(1, cache.Purge(now: 5));
    }

    [Fact]
    public void Purge_ForgetsOnlyTheLapsedEntry()
    {
        var cache = TwoKeyCache();

        Assert.False(cache.TryGetValue("a", now: 5, out _));
        Assert.True(cache.TryGetValue("b", now: 5, out var value));
        Assert.Equal(2, value);
    }

    private static TtlCache<string, int> CacheWith(string key, int value, int now)
    {
        var cache = new TtlCache<string, int>(5);
        cache.Set(key, value, now);
        return cache;
    }

    private static TtlCache<string, int> RewrittenCache()
    {
        var cache = CacheWith("a", 1, now: 0);
        cache.Set("a", 2, now: 3);
        return cache;
    }

    private static TtlCache<string, int> TwoKeyCache()
    {
        var cache = CacheWith("a", 1, now: 0);
        cache.Set("b", 2, now: 4);
        return cache;
    }

    private static TtlCache<string, int> TwoLifeCache()
    {
        var cache = CacheWith("early", 1, now: 0);
        cache.Set("late", 2, now: 4);
        return cache;
    }

    [Fact]
    public void Purge_WithNothingLapsed_ForgetsNothing()
    {
        var cache = new TtlCache<string, int>(5);

        Assert.Equal(0, cache.Purge(now: 0));

        cache.Set("a", 1, now: 0);

        Assert.Equal(0, cache.Purge(now: 4));
        Assert.Equal(1, cache.Count(now: 4));
    }

    [Fact]
    public void Purge_BackwardTime_Throws()
    {
        var cache = new TtlCache<string, int>(5);
        cache.Set("a", 1, now: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => cache.Purge(now: 4));
    }
}
