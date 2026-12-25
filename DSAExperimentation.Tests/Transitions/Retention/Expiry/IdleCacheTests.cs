using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// Idle expiration's rule beside TtlCache's: a read restarts the life, so an entry lapses only after a
// full timeout without a use; a set restarts it too, an untouched entry lapses on schedule, and the
// purge forgets a lapsed key rather than hiding it.
public sealed partial class IdleCacheTests
{
    private const int IdleTimeout = 5;

    [Fact]
    public void TryGetValue_WithNoReads_LapsesAtTheTimeout()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 0);

        Assert.False(cache.TryGetValue("a", now: IdleTimeout, out _));
    }

    [Fact]
    public void TryGetValue_JustBeforeTheTimeout_Hits()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 0);

        Assert.True(cache.TryGetValue("a", now: IdleTimeout - 1, out var value));
        Assert.Equal(1, value);
    }

    [Fact]
    public void TryGetValue_ARead_RestartsTheLife()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 0);

        Assert.True(cache.TryGetValue("a", now: 4, out _));
        Assert.True(cache.TryGetValue("a", now: 8, out _));
        Assert.False(cache.TryGetValue("a", now: 14, out _));
    }

    [Fact]
    public void TryGetValue_AnUnknownKey_ReturnsFalse()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);

        Assert.False(cache.TryGetValue("missing", now: 0, out var value));
        Assert.Equal(0, value);
    }

    [Fact]
    public void Set_Again_RestartsTheLife()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 0);
        cache.Set("a", 2, now: 3);

        Assert.True(cache.TryGetValue("a", now: 7, out var value));
        Assert.Equal(2, value);
    }

    [Fact]
    public void Count_LetsLapsedEntriesGo()
    {
        var cache = CacheWithTwoEntries();

        Assert.Equal(2, cache.Count(now: IdleTimeout - 1));
        Assert.Equal(0, cache.Count(now: IdleTimeout));
    }

    [Fact]
    public void Remove_ForgetsTheKeyEarly()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 0);

        Assert.True(cache.Remove("a"));
        Assert.False(cache.TryGetValue("a", now: 1, out _));
        Assert.Equal(0, cache.Count(now: 1));
    }

    [Fact]
    public void Remove_AnUnknownKey_ChangesNothing() =>
        Assert.False(new IdleCache<string, int>(IdleTimeout).Remove("missing"));

    [Fact]
    public void Constructor_ANonPositiveTimeout_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new IdleCache<string, int>(0));

    [Fact]
    public void TryGetValue_BackwardTime_Throws()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => cache.TryGetValue("a", now: 4, out _));
    }

    [Fact]
    public void Purge_AReadRefreshedEntry_LivesToTheRefreshedExpiry()
    {
        var cache = new IdleCache<string, int>(5);
        cache.Set("a", 1, now: 0);
        Assert.True(cache.TryGetValue("a", now: 4, out _));

        Assert.Equal(0, cache.Purge(now: 8));
        Assert.Equal(1, cache.Purge(now: 9));
    }

    [Fact]
    public void Purge_WithNothingLapsed_ForgetsNothing()
    {
        var cache = new IdleCache<string, int>(5);

        Assert.Equal(0, cache.Purge(now: 0));

        cache.Set("a", 1, now: 0);

        Assert.Equal(0, cache.Purge(now: 4));
        Assert.Equal(1, cache.Count(now: 4));
    }

    [Fact]
    public void Purge_BackwardTime_Throws()
    {
        var cache = new IdleCache<string, int>(5);
        cache.Set("a", 1, now: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => cache.Purge(now: 4));
    }

    private static IdleCache<string, int> CacheWithTwoEntries()
    {
        var cache = new IdleCache<string, int>(IdleTimeout);
        cache.Set("a", 1, now: 0);
        cache.Set("b", 2, now: 0);
        return cache;
    }
}
