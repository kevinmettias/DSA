using DSAExperimentation.Relations.Maps;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Transitions.Retention.Expiry;

// What a cache or a set of lapsing keys does when its lives wait in a deadline queue: each entry holds its value and the
// moment it lapses, and every start of a life schedules the key. TtlCache, IdleCache and QueueExpirySet are this body; they
// differ in what a value is and in which call starts a life again.
//
// A deadline queue cannot move what it holds, so a life that was started again leaves its earlier turn behind. A turn that
// comes up therefore ends its key only when the key's own moment has come too. A key's moment never moves earlier, so
// whichever of its turns comes up first, the key goes in the same purge.
//
// Time is passed in, never read (§17.6c), and must not run backwards; the deadline queue refuses it. The queue may refuse a
// deadline as well - a bucketed one refuses any beyond its horizon - so a life is scheduled before it is recorded, and a
// refused one changes nothing.
internal sealed class TimedEntries<TKey, TValue, TLives>(int timeToLive, TLives lives)
    where TKey : notnull
    where TLives : IDeadlineQueue<TKey>
{
    private readonly HashMap<TKey, (TValue Value, int Expiry)> _entries = new();

    // Reads a key's value without starting its life again.
    internal bool TryGetValue(TKey key, int now, out TValue value)
    {
        Purge(now);
        var alive = _entries.TryGetValue(key, out var entry);
        value = entry.Value;
        return alive;
    }

    // Reads a key's value and starts its life again when it is alive.
    internal bool TryRenew(TKey key, int now, out TValue value)
    {
        if (!TryGetValue(key, now, out value))
        {
            return false;
        }

        Start(key, value, now);
        return true;
    }

    // Stores a value and starts its key's life, whether or not the key was alive.
    internal void Set(TKey key, TValue value, int now)
    {
        Purge(now);
        Start(key, value, now);
    }

    // Counts the entries alive now.
    internal int Count(int now)
    {
        Purge(now);
        return _entries.Count;
    }

    // Lets every key go whose life has ended, and says how many went.
    internal int Purge(int now)
    {
        var gone = 0;

        while (lives.TryTake(now, out var key))
        {
            if (_entries.TryGetValue(key, out var entry) && entry.Expiry <= now)
            {
                _entries.TryRemove(key);
                gone++;
            }
        }

        return gone;
    }

    // Lets a key go before its life ends; its turn in the queue will find nothing to end.
    internal bool Remove(TKey key) => _entries.TryRemove(key);

    private void Start(TKey key, TValue value, int now)
    {
        var expiry = ExpiryTimes.After(now, timeToLive);
        lives.Schedule(key, expiry, now);
        _entries.Set(key, (value, expiry));
    }
}
