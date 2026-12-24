using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// 2Q (Johnson and Shasha, 1994, the full version). A new key waits in a short queue, first in first out,
// where being used again counts for nothing, since the uses that follow a first one closely say little.
// What leaves that queue is remembered by name only, and a key asked for while remembered goes to the main
// list, which is kept by recency: it was wanted again after the first flurry was over.
//
// A struct whose state lives in the segments it references, so a copy shares one history. The default value
// has none and is not a usable policy.
/// <summary>An eviction policy that keeps by recency only the keys asked for again after they had left.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct TwoQueueEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private const int Waiting = 0;
    private const int Main = 1;
    private const int Remembered = 2;
    private const int Segments = 3;

    // The paper's advice: a quarter of the cache for the queue, and names for half as many as it holds.
    private const int WaitingShare = 4;
    private const int RememberedShare = 2;

    private readonly KeyedSegments<TKey> _keys = new(Segments);
    private readonly int _mostWaiting;
    private readonly int _mostRemembered;

    /// <summary>Creates a policy with no key recorded, a quarter of the cache for new keys.</summary>
    /// <param name="capacity">How many entries the cache holds, at least 1.</param>
    public TwoQueueEvictionPolicy(int capacity)
        : this(Math.Max(1, capacity / WaitingShare), Math.Max(1, capacity / RememberedShare)) => ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="mostWaiting">How many new keys may stay while the main list has keys to give up, at least 1.</param>
    /// <param name="mostRemembered">How many keys to remember after they left, at least 1.</param>
    public TwoQueueEvictionPolicy(int mostWaiting, int mostRemembered)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(mostWaiting, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(mostRemembered, 1);
        _mostWaiting = mostWaiting;
        _mostRemembered = mostRemembered;
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (_keys.TryFind(key, out var segment) && segment == Main)
        {
            _keys.PlaceFirst(key, Main);
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key)
    {
        _keys.PlaceFirst(key, _keys.TryFind(key, out _) ? Main : Waiting);

        // Forgotten only now, so that the newcomer's own name was still there to be read.
        while (_keys.CountOf(Remembered) > _mostRemembered)
        {
            _keys.TakeLast(Remembered);
        }
    }

    /// <inheritdoc/>
    public void OnRemove(TKey key) => _keys.Remove(key);

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        var waiting = _keys.CountOf(Waiting);

        if (waiting > _mostWaiting || (waiting > 0 && _keys.CountOf(Main) == 0))
        {
            var victim = _keys.LastOf(Waiting);
            _keys.PlaceFirst(victim, Remembered);

            return victim;
        }

        return _keys.CountOf(Main) > 0 ? _keys.TakeLast(Main) : throw new InvalidOperationException(CacheConstants.NoVictimMessage);
    }
}
