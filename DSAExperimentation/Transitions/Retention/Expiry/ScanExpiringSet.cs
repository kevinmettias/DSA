namespace DSAExperimentation.Transitions.Retention.Expiry;

// Keys that lapse, kept in nothing but a list (program S; the problem-minimal arm of IExpiringSet): each key and its
// expiry, found by a scan, and a count that drops every ended life in one pass - O(n) a call, with no map, queue or
// ordered set. It wins while few keys are alive at once.
/// <summary>A set of keys that each lapse a fixed time after their life last started, kept in a scanned list.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public sealed class ScanExpiringSet<TKey> : IExpiringSet<TKey>
    where TKey : notnull
{
    // The position PositionOf reports for a key the list does not hold.
    private const int NotHeld = -1;

    private readonly List<(TKey Key, int Expiry)> _lives = [];
    private readonly int _timeToLive;
    private int _latest = int.MinValue;

    /// <summary>Creates an empty set whose keys each live for a fixed time.</summary>
    /// <param name="timeToLive">How long a key lives after its life starts, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
    public ScanExpiringSet(int timeToLive)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeToLive, 1);
        _timeToLive = timeToLive;
    }

    /// <inheritdoc/>
    public void Set(TKey key, int now)
    {
        Advance(now);
        var position = PositionOf(key);

        if (position == NotHeld)
        {
            _lives.Add((key, ExpiryTimes.After(now, _timeToLive)));
            return;
        }

        _lives[position] = (key, ExpiryTimes.After(now, _timeToLive));
    }

    /// <inheritdoc/>
    public bool TryRenew(TKey key, int now)
    {
        Advance(now);
        var position = PositionOf(key);

        if (position == NotHeld || _lives[position].Expiry <= now)
        {
            return false;
        }

        _lives[position] = (key, ExpiryTimes.After(now, _timeToLive));
        return true;
    }

    /// <inheritdoc/>
    public int CountAlive(int now)
    {
        Advance(now);
        var kept = 0;

        // Compacts the living entries to the front in place, so a count allocates nothing.
        for (var position = 0; position < _lives.Count; position++)
        {
            if (_lives[position].Expiry > now)
            {
                _lives[kept++] = _lives[position];
            }
        }

        _lives.RemoveRange(kept, _lives.Count - kept);
        return _lives.Count;
    }

    private void Advance(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, TimedConstants.TimeRunsBackwardsMessage);
        }

        _latest = now;
    }

    private int PositionOf(TKey key)
    {
        for (var position = 0; position < _lives.Count; position++)
        {
            if (EqualityComparer<TKey>.Default.Equals(_lives[position].Key, key))
            {
                return position;
            }
        }

        return NotHeld;
    }
}
