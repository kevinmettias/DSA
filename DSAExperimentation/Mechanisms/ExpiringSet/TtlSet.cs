using DSAExperimentation.Mechanisms.TtlCache;

namespace DSAExperimentation.Mechanisms.ExpiringSet;

// The review's expiration family, the deadline-queue configuration of an expiring set: a key's life is
// a TTL cache entry for the key with an unused value, so the set inherits the cache's deadline-queue
// expiry and its renewal trick rather than repeating its own FIFO of lives. Same relation, different
// machinery - the comparison the capability exists to make possible.
/// <summary>A set of keys that each lapse a fixed time after their life last started, over a TTL cache.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <param name="timeToLive">How long a key lives after its life starts or restarts, at least 1.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
public sealed class TtlSet<TKey>(int timeToLive) : IExpiringSet<TKey>
    where TKey : notnull
{
    private readonly TtlCache<TKey, bool> _lives = new(timeToLive);

    /// <summary>Starts a key's life now, whether or not it was alive.</summary>
    /// <param name="key">The key.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public void Set(TKey key, int now) => _lives.Set(key, true, now);

    /// <summary>Starts a living key's life again from now.</summary>
    /// <param name="key">The key.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the key was alive and its life started again; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryRenew(TKey key, int now)
    {
        if (!_lives.TryGetValue(key, now, out _))
        {
            return false;
        }

        _lives.Set(key, true, now);
        return true;
    }

    /// <summary>Counts the keys still alive now, letting every lapsed one go.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>The number of keys whose life has not yet ended.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public int CountAlive(int now) => _lives.Count(now);
}
