using DSAExperimentation.DataStructures.HashMap;
using DSAExperimentation.Mechanisms.DeadlineQueue;

namespace DSAExperimentation.Mechanisms.IdleCache;

// The review's expiration axis (the architecture review of 2026-12-04, its Mechanisms family) lists
// none, TTL and idle expiration. TtlCache is the TTL configuration: a life measured from the last set.
// This is the idle configuration: a read restarts the life, so an entry lapses only after a full
// timeout passes without a use - the rule a caller wants when the cache is a session table or a
// working set, where being used is evidence of being wanted, and the opposite of the TTL rule when
// refusing to extend a value's life is the point.
//
// It composes the same two mechanisms TtlCache does: the hash map holds the values, the deadline
// queue holds one entry per life, so purging takes every lapsed life without scanning the map. A
// renewal - a set, or here a read - schedules a new life and overwrites the key's expiry; earlier
// entries stay in the queue as stale entries the purge skips by comparing the recorded expiry with
// the map's current one. Time is passed in, never read (§17.6c), and must not run backwards - the
// deadline queue enforces it. An expiry saturates rather than wrapping.
/// <summary>A key-value map whose entries lapse a fixed time after they were last used or set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class IdleCache<TKey, TValue>
    where TKey : notnull
{
    private readonly HashMap<TKey, TValue> _values = new();
    private readonly HashMap<TKey, int> _expiryByKey = new();
    private readonly DeadlineQueue<Life> _lives = new();
    private readonly int _idleTimeout;

    /// <summary>Creates an empty cache whose entries each live for a fixed time after their last use.</summary>
    /// <param name="idleTimeout">How long an entry lives after it is last used or set, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="idleTimeout"/> is below 1.</exception>
    public IdleCache(int idleTimeout)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(idleTimeout, 1);
        _idleTimeout = idleTimeout;
    }

    /// <summary>Stores a value under a key and starts its life now, whether or not it was alive.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public void Set(TKey key, TValue value, int now)
    {
        Purge(now);

        _values.Set(key, value);
        Renew(key, now);
    }

    /// <summary>Reads a key's value, unless its life has ended, restarting the life when it is alive.</summary>
    /// <param name="key">The key to read.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <param name="value">The stored value when the key is alive; otherwise <c>default</c>.</param>
    /// <returns>true when the key is alive and its value was read; false when it is unknown or has lapsed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryGetValue(TKey key, int now, out TValue value)
    {
        Purge(now);

        if (!_values.TryGetValue(key, out value))
        {
            return false;
        }

        Renew(key, now);
        return true;
    }

    /// <summary>Counts the entries still alive now, letting every lapsed one go.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>The number of entries whose life has not yet ended.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public int Count(int now)
    {
        Purge(now);
        return _values.Count;
    }

    /// <summary>Forgets a key before its life would end, leaving its queued life to be skipped at purge.</summary>
    /// <param name="key">The key to forget.</param>
    /// <returns>true when the key was present; false when it was unknown.</returns>
    public bool Remove(TKey key)
    {
        var removed = _values.TryRemove(key);
        _expiryByKey.TryRemove(key);
        return removed;
    }

    // Schedules a new life for a key and makes it the current one; an earlier queued life for the same
    // key becomes stale, which the purge detects by the recorded expiry not matching.
    private void Renew(TKey key, int now)
    {
        var expiry = ExpiryOf(now);
        _expiryByKey.Set(key, expiry);
        _lives.Schedule(new Life(key, expiry), expiry, now);
    }

    // Takes every life whose expiry has arrived and forgets its key, unless a later renewal replaced
    // that life - the recorded expiry no longer matching is exactly the renewal case.
    private void Purge(int now)
    {
        while (_lives.TryTake(now, out var life))
        {
            if (_expiryByKey.TryGetValue(life.Key, out var expiry) && expiry == life.Expiry)
            {
                _expiryByKey.TryRemove(life.Key);
                _values.TryRemove(life.Key);
            }
        }
    }

    // An expiry saturates rather than wrapping: a time so close to the int's end that the life would
    // overflow lives until the end of time instead of lapsing at once.
    private int ExpiryOf(int now) => (int)Math.Min((long)now + _idleTimeout, int.MaxValue);

    private readonly record struct Life(TKey Key, int Expiry);
}
