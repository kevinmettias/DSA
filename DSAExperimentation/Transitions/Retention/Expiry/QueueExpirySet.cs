using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Transitions.Retention.Expiry;

// The expiring set over any deadline queue: TimedEntries with nothing to keep but the key, its lives in the heap, the
// bucketed ring, the priority queue over any heap, or the scan. TtlSet is the cache over the first of them read as a set.
//
// The queue is the caller's, so the set says what it requires of one: it must start empty, which the constructor checks,
// and accept a deadline one life ahead, which IDeadlineQueue has no way to ask. A bucketed queue whose horizon is shorter
// than the life refuses such a deadline by throwing, and the set is then as it was.
/// <summary>A set of keys that each lapse a fixed time after their life last started, their lives in any deadline queue.</summary>
/// <typeparam name="TKey">The keys the set holds.</typeparam>
/// <typeparam name="TLives">The deadline queue holding one entry per started life, empty.</typeparam>
public sealed class QueueExpirySet<TKey, TLives> : IExpiringSet<TKey>
    where TKey : notnull
    where TLives : class, IDeadlineQueue<TKey>
{
    private const string NotEmptyMessage = "The deadline queue must start empty.";

    private readonly TimedEntries<TKey, bool, TLives> _entries;

    /// <summary>Creates an empty set whose keys each live a fixed time, their lives queued in an empty deadline queue.</summary>
    /// <param name="timeToLive">How long a key lives after its life starts, at least 1.</param>
    /// <param name="lives">The deadline queue the lives are scheduled in, empty and accepting deadlines one life ahead.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
    /// <exception cref="ArgumentException"><paramref name="lives"/> is not empty.</exception>
    public QueueExpirySet(int timeToLive, TLives lives)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(timeToLive, 1);
        ArgumentNullException.ThrowIfNull(lives);

        if (lives.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(lives));
        }

        _entries = new(timeToLive, lives);
    }

    /// <inheritdoc/>
    public void Set(TKey key, int now) => _entries.Set(key, true, now);

    /// <inheritdoc/>
    public bool TryRenew(TKey key, int now) => _entries.TryRenew(key, now, out _);

    /// <inheritdoc/>
    public int CountAlive(int now) => _entries.Count(now);
}
