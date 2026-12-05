using DSAExperimentation.Mechanisms.TtlCache;

namespace DSAExperimentation.Mechanisms.Leases;

// The review's expiration family (the architecture review of 2026-12-04, its Mechanisms family) names
// "leases and rate limiters". A lease is a key held by an acquirer for a fixed time, renewable while
// held and releasable early; while it is held nobody else acquires the key, and when it lapses the key
// is free again. The set composes the TTL cache rather than reimplementing expiry: holding is presence,
// acquiring is a presence check followed by a set, renewing restarts the life, and releasing removes
// the entry before its life ends.
//
// Time is passed in, never read (§17.6c), and must not run backwards (the cache's deadline queue
// enforces it).
/// <summary>A set of leased keys: one holder at a time, each lease lapsing a fixed time after it was acquired or renewed.</summary>
/// <typeparam name="TKey">The leased key type.</typeparam>
/// <param name="leaseLength">How long a lease lives after it is acquired or renewed, at least 1.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="leaseLength"/> is below 1.</exception>
public sealed class LeaseSet<TKey>(int leaseLength)
    where TKey : notnull
{
    private readonly TtlCache<TKey, bool> _leases = new(leaseLength);

    /// <summary>Acquires a key when no live lease holds it, starting a lease now.</summary>
    /// <param name="key">The key to acquire.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the key was free and is now leased; false when another lease still holds it.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryAcquire(TKey key, int now)
    {
        if (_leases.TryGetValue(key, now, out _))
        {
            return false;
        }

        _leases.Set(key, true, now);
        return true;
    }

    /// <summary>Restarts a live lease from now; a key that is unknown or has lapsed stays free.</summary>
    /// <param name="key">The key whose lease to renew.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the key was leased and its lease started again; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryRenew(TKey key, int now)
    {
        if (!_leases.TryGetValue(key, now, out _))
        {
            return false;
        }

        _leases.Set(key, true, now);
        return true;
    }

    /// <summary>Ends a live lease early, so the key is free from now on.</summary>
    /// <param name="key">The key whose lease to end.</param>
    /// <returns>true when the key was leased; false when it was free already.</returns>
    public bool Release(TKey key) => _leases.Remove(key);

    /// <summary>Tells whether a live lease holds the key at a named moment.</summary>
    /// <param name="key">The key to ask about.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the key is leased; false when it is free or its lease has lapsed.</returns>
    public bool IsHeld(TKey key, int now) => _leases.TryGetValue(key, now, out _);

    /// <summary>Counts the keys whose leases are alive now.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>The number of live leases.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public int CountHeld(int now) => _leases.Count(now);
}
