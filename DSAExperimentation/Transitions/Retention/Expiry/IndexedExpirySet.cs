using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

namespace DSAExperimentation.Transitions.Retention.Expiry;

// Keys that lapse are an indexed priority queue whose priorities are the moments the keys lapse at: starting a life again
// moves its key, and counting pops the keys whose moment has come. Every life here is therefore a current one, which is
// what QueueExpirySet gives up: a deadline queue cannot move an item, so there a replaced life waits to be skipped. Nothing
// here needs all lives to be of one length. ExpiringSet knows that they are, so lives end in the order they started, and a
// plain queue is enough.
/// <summary>A set of keys that each lapse a fixed time after their life last started, their lives in any indexed priority queue.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TLives">The queue holding each key by the moment it lapses.</typeparam>
public sealed class IndexedExpirySet<TKey, TLives> : IExpiringSet<TKey>
    where TKey : notnull
    where TLives : class, IIndexedPriorityQueue<TKey, int, MinHeapOrder<int>>
{
    private const string NotEmptyMessage = "The queue of lives must start empty.";

    private readonly TLives _lives;
    private readonly int _timeToLive;
    private ForwardTime _time = new();

    /// <summary>Creates an empty set whose keys each live for a fixed time, their lives kept in an empty queue.</summary>
    /// <param name="timeToLive">How long a key lives after its life starts, at least 1.</param>
    /// <param name="lives">The queue the lives are kept in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is below 1.</exception>
    /// <exception cref="ArgumentException"><paramref name="lives"/> is not empty.</exception>
    public IndexedExpirySet(int timeToLive, TLives lives)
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
        LetEndedLivesGo(now);
        var expiry = ExpiryTimes.After(now, _timeToLive);

        if (_lives.Contains(key))
        {
            _lives.Update(key, expiry);
            return;
        }

        _lives.Push(key, expiry);
    }

    /// <inheritdoc/>
    public bool TryRenew(TKey key, int now)
    {
        LetEndedLivesGo(now);

        if (!_lives.Contains(key))
        {
            return false;
        }

        _lives.Update(key, ExpiryTimes.After(now, _timeToLive));
        return true;
    }

    /// <inheritdoc/>
    public int CountAlive(int now)
    {
        LetEndedLivesGo(now);
        return _lives.Count;
    }

    private void LetEndedLivesGo(int now)
    {
        _time.AdvanceTo(now);

        while (_lives.TryPeek(out _, out var expiry) && expiry <= now)
        {
            _lives.TryPop(out _, out _);
        }
    }
}
