using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Mechanisms.Timed;

// Keys that lapse, their lives kept in any ordered set (program S; the general arm of IExpiringSet): each life is an
// (expiry, sequence) pair in an injected IRemovableOrderedSet, a key's current life is replaced when its life starts
// again, and a count deletes the least lives while they have ended. It needs nothing of the time-to-live's shape - a
// life of any length would order the same - which is the knowledge ExpiringSet adds: with one fixed time-to-live, lives
// end in the order they start, so a queue replaces the ordered set and a replaced life can wait in it.
/// <summary>A set of keys that each lapse a fixed time after their life last started, their lives in any ordered set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TLives">The ordered set holding each key's current (expiry, sequence) life.</typeparam>
public sealed class OrderedExpirySet<TKey, TLives> : IExpiringSet<TKey>
    where TKey : notnull
    where TLives : class, IRemovableOrderedSet<(int Expiry, long Sequence)>
{
    private const string NotEmptyMessage = "The ordered set of lives must start empty.";

    private readonly TLives _lives;
    private readonly HashMap<TKey, (int Expiry, long Sequence)> _lifeOf = new();
    private readonly HashMap<long, TKey> _keyOf = new();
    private readonly int _timeToLive;
    private long _nextSequence;
    private int _latest = int.MinValue;

    /// <summary>Creates an empty set whose keys each live for a fixed time, their lives kept in an empty ordered set.</summary>
    /// <param name="timeToLive">How long a key lives after its life starts, at least 1.</param>
    /// <param name="lives">The ordered set the lives are kept in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
    /// <exception cref="ArgumentException"><paramref name="lives"/> is not empty.</exception>
    public OrderedExpirySet(int timeToLive, TLives lives)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeToLive, 1);
        ArgumentNullException.ThrowIfNull(lives);

        if (lives.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(lives));
        }

        (_timeToLive, _lives) = (timeToLive, lives);
    }

    /// <inheritdoc/>
    public void Set(TKey key, int now)
    {
        Advance(now);
        StartLife(key, now);
    }

    /// <inheritdoc/>
    public bool TryRenew(TKey key, int now)
    {
        Advance(now);

        if (!_lifeOf.TryGetValue(key, out var life) || life.Expiry <= now)
        {
            return false;
        }

        StartLife(key, now);
        return true;
    }

    /// <inheritdoc/>
    public int CountAlive(int now)
    {
        Advance(now);

        while (_lives.TryGetMinimum(out var least) && least.Expiry <= now)
        {
            _lives.TryDelete(least);
            _keyOf.TryGetValue(least.Sequence, out var key);
            _keyOf.TryRemove(least.Sequence);
            _lifeOf.TryRemove(key);
        }

        return _lifeOf.Count;
    }

    private void Advance(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, TimedConstants.TimeRunsBackwardsMessage);
        }

        _latest = now;
    }

    // The key's current life, if any, leaves the set before its new one enters.
    private void StartLife(TKey key, int now)
    {
        if (_lifeOf.TryGetValue(key, out var old))
        {
            _lives.TryDelete(old);
            _keyOf.TryRemove(old.Sequence);
        }

        var life = (ExpiryTimes.After(now, _timeToLive), _nextSequence++);
        _lives.Insert(life);
        _lifeOf.Set(key, life);
        _keyOf.Set(life.Item2, key);
    }
}
