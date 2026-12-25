namespace DSAExperimentation.Transitions.Retention.Expiry;

// The review's expiration family (the architecture review of 2026-12-04, its Mechanisms family) names
// expiring sets as one of its configurations. The relation is: a key's life starts now and lapses a
// fixed time later, a live key can have its life restarted, and a count lets every lapsed key go -
// each call naming the moment, never reading a clock (§17.6c). Stating it lets the FIFO-of-lives and
// deadline-queue configurations answer the same script with different costs, which is what the tests
// compare. A life that would end past int.MaxValue ends at int.MaxValue instead of wrapping (the audit
// after the 2026-12-09 review): every arm takes the end from ExpiryTimes, and a law holds them to it.
/// <summary>A set of keys that each lapse a fixed time after their life last started.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public interface IExpiringSet<TKey>
    where TKey : notnull
{
    /// <summary>Starts a key's life now, whether or not it was alive.</summary>
    /// <param name="key">The key.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    void Set(TKey key, int now);

    /// <summary>Starts a living key's life again from now; a key that is unknown or has lapsed stays out.</summary>
    /// <param name="key">The key.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the key was alive and its life started again; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    bool TryRenew(TKey key, int now);

    /// <summary>Counts the keys still alive now, letting every lapsed one go.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>The number of keys whose life has not yet ended.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    int CountAlive(int now);
}
