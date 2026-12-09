using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Timed;

// The expiring set over any deadline queue (program S; the general arm that makes the deadline family's arms expiring-set
// configurations): each key's current expiry in a hash map, and one queued life per start of a life, the key itself the
// queued item, in an injected IDeadlineQueue - the heap, the bucketed ring, the priority queue over any heap, or the scan.
// A taken key is let go only when its current expiry has also arrived; a renewal moved it later, which is exactly the
// stale life to skip, and expiries never move earlier, so a key whose current expiry has arrived goes in the same purge
// whichever of its lives comes out first. TtlSet is this arm with the binary-heap deadline queue fixed inside a cache.
/// <summary>A set of keys that each lapse a fixed time after their life last started, their lives in any deadline queue.</summary>
/// <typeparam name="TKey">The keys the set holds.</typeparam>
/// <typeparam name="TLives">The deadline queue holding one entry per started life, empty.</typeparam>
public sealed class QueueExpirySet<TKey, TLives> : IExpiringSet<TKey>
    where TKey : notnull
    where TLives : class, IDeadlineQueue<TKey>
{
    private readonly HashMap<TKey, int> _expiryByKey = new();
    private readonly TLives _lives;
    private readonly int _timeToLive;

    /// <summary>Creates an empty set whose keys each live a fixed time, their lives queued in an empty deadline queue.</summary>
    /// <param name="timeToLive">How long a key lives after its life starts, at least 1.</param>
    /// <param name="lives">The deadline queue the lives are scheduled in, empty and accepting deadlines one life ahead.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
    public QueueExpirySet(int timeToLive, TLives lives)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeToLive, 1);
        ArgumentNullException.ThrowIfNull(lives);
        (_timeToLive, _lives) = (timeToLive, lives);
    }

    /// <inheritdoc/>
    public void Set(TKey key, int now)
    {
        Purge(now);
        Start(key, now);
    }

    /// <inheritdoc/>
    public bool TryRenew(TKey key, int now)
    {
        Purge(now);

        if (!_expiryByKey.HasKey(key))
        {
            return false;
        }

        Start(key, now);
        return true;
    }

    /// <inheritdoc/>
    public int CountAlive(int now)
    {
        Purge(now);
        return _expiryByKey.Count;
    }

    // Lets every key go whose current life has ended: each life taken is the key's current one or a stale one a later start
    // replaced, and only the first has an expiry that has arrived.
    private void Purge(int now)
    {
        while (_lives.TryTake(now, out var key))
        {
            if (_expiryByKey.TryGetValue(key, out var expiry) && expiry <= now)
            {
                _expiryByKey.TryRemove(key);
            }
        }
    }

    // Starts a key's life now: its expiry recorded and its life queued, an expiry that would pass the int's end saturating.
    private void Start(TKey key, int now)
    {
        var expiry = (int)Math.Min((long)now + _timeToLive, int.MaxValue);
        _expiryByKey.Set(key, expiry);
        _lives.Schedule(key, expiry, now);
    }
}
