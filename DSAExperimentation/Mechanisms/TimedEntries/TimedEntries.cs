using DSAExperimentation.Mechanisms.DeadlineQueue;
using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.TimedEntries;

// The expiration family's shared machinery (the architecture review of 2026-12-04, its Mechanisms
// family): a key-value map whose entries lapse a fixed time after their life was last renewed, with
// the hash map holding the values and the deadline queue holding one entry per life so a purge takes
// every lapsed life without scanning the map. TtlCache and IdleCache differ only in what renews a
// life - a set alone, or a set or a successful read - so the store states both reads and each cache
// decides which one its rule uses, instead of both carrying the same purge, saturated expiry and
// stale-entry skip.
//
// Internal by design: the two caches are the stated configurations, and this is the body they share.
// A renewal schedules a new life and overwrites the key's expiry; the earlier entry stays in the
// queue as a stale entry the purge skips by comparing the recorded expiry with the map's current one.
// Time is passed in, never read (§17.6c), and must not run backwards - the deadline queue enforces it.
// An expiry saturates rather than wrapping.
internal sealed class TimedEntries<TKey, TValue>
    where TKey : notnull
{
    private readonly HashMap<TKey, TValue> _values = new();
    private readonly HashMap<TKey, int> _expiryByKey = new();
    private readonly DeadlineQueue<Life> _lives = new();
    private readonly int _timeToLive;

    internal TimedEntries(int timeToLive) => _timeToLive = timeToLive;

    // Reads a key's value without renewing its life: the TTL rule.
    internal bool TryGetValue(TKey key, int now, out TValue value)
    {
        Purge(now);
        return _values.TryGetValue(key, out value);
    }

    // Reads a key's value and renews its life on a hit: the idle rule.
    internal bool TryGetAndRenew(TKey key, int now, out TValue value)
    {
        Purge(now);

        if (!_values.TryGetValue(key, out value))
        {
            return false;
        }

        Renew(key, now);
        return true;
    }

    // Stores a value and starts (or restarts) its life now, whether or not it was alive.
    internal void Set(TKey key, TValue value, int now)
    {
        Purge(now);
        _values.Set(key, value);
        Renew(key, now);
    }

    // Counts the entries still alive now, letting every lapsed one go.
    internal int Count(int now)
    {
        Purge(now);
        return _values.Count;
    }

    // Forgets every lapsed entry now, the explicit-cleanup form of the eviction-timing axis, and
    // reports how many entries it forgot.
    internal int PurgeNow(int now) => Purge(now);

    // Forgets a key before its life would end, leaving its queued life to be skipped at purge.
    internal bool Remove(TKey key)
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
    // that life - the recorded expiry no longer matching is exactly the renewal case. Returns how many
    // entries it forgot.
    private int Purge(int now)
    {
        var forgotten = 0;

        while (_lives.TryTake(now, out var life))
        {
            if (_expiryByKey.TryGetValue(life.Key, out var expiry) && expiry == life.Expiry)
            {
                _expiryByKey.TryRemove(life.Key);
                _values.TryRemove(life.Key);
                forgotten++;
            }
        }

        return forgotten;
    }

    // An expiry saturates rather than wrapping: a time so close to the int's end that the life would
    // overflow lives until the end of time instead of lapsing at once.
    private int ExpiryOf(int now) => (int)Math.Min((long)now + _timeToLive, int.MaxValue);

    private readonly record struct Life(TKey Key, int Expiry);
}
