using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Transitions.Retention.Expiry;

// The review's expiration family (the architecture review of 2026-12-04, its Mechanisms family) names
// "expiring sets and maps, TTL caches" beside the deadline managers. This is the TTL map: each key's
// value lapses a fixed time after the key was last set, and a lapsed key is forgotten, not just hidden.
// Its machinery is TimedEntries', shared with IdleCache: the hash map holds the values and the deadline
// queue one entry per life, so purging takes every lapsed life without scanning the map.
//
// A renewal (setting a key again) schedules a new life and overwrites the key's expiry; the earlier
// entry stays in the deadline queue as a stale entry the purge skips by comparing the recorded expiry
// with the map's current one, which is ExpiringSet's own renewal trick. Time is passed in, never read
// (§17.6c), and must not run backwards - the deadline queue enforces it.
//
// Only a set renews a life here; IdleCache is the configuration whose read does too.
/// <summary>A key-value map whose entries lapse a fixed time after they were last set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class TtlCache<TKey, TValue>
    where TKey : notnull
{
    private readonly TimedEntries<TKey, TValue, DeadlineQueue<TKey>> _entries;

    /// <summary>Creates an empty cache whose entries each live for a fixed time.</summary>
    /// <param name="timeToLive">How long an entry lives after it is set, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
    public TtlCache(int timeToLive)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeToLive, 1);
        _entries = new(timeToLive, new());
    }

    /// <summary>Stores a value under a key and starts its life now, whether or not it was alive.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public void Set(TKey key, TValue value, int now) => _entries.Set(key, value, now);

    /// <summary>Restarts a live key's life, keeping its value.</summary>
    /// <param name="key">The key to renew.</param>
    /// <param name="now">The current moment, never earlier than one already named.</param>
    /// <returns>true when the key was alive; false when it is absent or lapsed.</returns>
    public bool TryRenew(TKey key, int now) => _entries.TryRenew(key, now, out _);

    /// <summary>Reads a key's value, unless its life has ended.</summary>
    /// <param name="key">The key to read.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <param name="value">The stored value when the key is alive; otherwise <c>default</c>.</param>
    /// <returns>true when the key is alive and its value was read; false when it is unknown or has lapsed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryGetValue(TKey key, int now, out TValue value) => _entries.TryGetValue(key, now, out value);

    /// <summary>Counts the entries still alive now, letting every lapsed one go.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>The number of entries whose life has not yet ended.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public int Count(int now) => _entries.Count(now);

    /// <summary>Forgets every lapsed entry now, without waiting for a read or a set to purge them.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>How many entries were forgotten.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public int Purge(int now) => _entries.Purge(now);

    /// <summary>Forgets a key before its life would end, leaving its queued life to be skipped at purge.</summary>
    /// <param name="key">The key to forget.</param>
    /// <returns>true when the key was present; false when it was unknown.</returns>
    public bool Remove(TKey key) => _entries.Remove(key);
}
