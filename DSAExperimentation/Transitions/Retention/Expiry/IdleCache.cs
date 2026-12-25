using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Transitions.Retention.Expiry;

// The review's expiration axis (the architecture review of 2026-12-04, its Mechanisms family) lists
// none, TTL and idle expiration. TtlCache is the TTL configuration: a life measured from the last set.
// This is the idle configuration: a read restarts the life, so an entry lapses only after a full
// timeout passes without a use - the rule a caller wants when the cache is a session table or a
// working set, where being used is evidence of being wanted, and the opposite of the TTL rule when
// refusing to extend a value's life is the point.
//
// It uses TimedEntries, the machinery TtlCache shares: the hash map holds the values, the deadline
// queue one entry per life, and the saturated expiry, stale-life skip and purge are written once there.
// The two caches differ only in which read renews - this one's successful TryGetValue, which is
// TimedEntries' TryRenew, against TtlCache's renewal on set alone. Time is passed in, never read
// (§17.6c), and must not run backwards - the deadline queue enforces it.
/// <summary>A key-value map whose entries lapse a fixed time after they were last used or set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class IdleCache<TKey, TValue>
    where TKey : notnull
{
    private readonly TimedEntries<TKey, TValue, DeadlineQueue<TKey>> _entries;

    /// <summary>Creates an empty cache whose entries each live for a fixed time after their last use.</summary>
    /// <param name="idleTimeout">How long an entry lives after it is last used or set, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="idleTimeout"/> is below 1.</exception>
    public IdleCache(int idleTimeout)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(idleTimeout, 1);
        _entries = new(idleTimeout, new());
    }

    /// <summary>Stores a value under a key and starts its life now, whether or not it was alive.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public void Set(TKey key, TValue value, int now) => _entries.Set(key, value, now);

    /// <summary>Reads a key's value, unless its life has ended, restarting the life when it is alive.</summary>
    /// <param name="key">The key to read.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <param name="value">The stored value when the key is alive; otherwise <c>default</c>.</param>
    /// <returns>true when the key is alive and its value was read; false when it is unknown or has lapsed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryGetValue(TKey key, int now, out TValue value) => _entries.TryRenew(key, now, out value);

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
