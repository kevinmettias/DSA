using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// S3-FIFO (Yang, Zhang, Qiu, Yue and Rashmi, 2023): three queues, each first in first out, so a use never
// moves anything and only counts. New keys pass through a small queue, a tenth of the cache; one used more
// than once by the time it reaches the end goes on to the main queue, and the rest leave and are
// remembered by name. A key that comes back while remembered goes straight to the main queue, whose end
// sends a used key round again with one use fewer. Most keys are asked for once, so most of the work is
// done by the small queue.
//
// A struct whose state lives behind the references it holds, so a copy shares one history. The default
// value has none and is not a usable policy.
/// <summary>An eviction policy of three queues that keeps keys used again and drops the rest early.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct S3FifoEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private const int Small = 0;
    private const int Main = 1;
    private const int Remembered = 2;
    private const int Segments = 3;
    private const int SmallShare = 10;

    // Two bits count the uses, and one use while in the small queue is not enough to stay.
    private const int MostUses = 3;
    private const int UsesNotEnough = 1;

    private readonly KeyedSegments<TKey> _keys = new(Segments);
    private readonly HashMap<TKey, int> _uses = new();
    private readonly int _smallSize;
    private readonly int _mostRemembered;

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="capacity">How many entries the cache holds, at least 1.</param>
    public S3FifoEvictionPolicy(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        _smallSize = Math.Max(1, capacity / SmallShare);
        _mostRemembered = Math.Max(1, capacity - _smallSize);
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (_uses.TryGetValue(key, out var uses))
        {
            _uses.Set(key, Math.Min(MostUses, uses + 1));
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key)
    {
        _keys.PlaceFirst(key, _keys.TryFind(key, out _) ? Main : Small);
        _uses.Set(key, 0);

        while (_keys.CountOf(Remembered) > _mostRemembered)
        {
            _keys.TakeLast(Remembered);
        }
    }

    /// <inheritdoc/>
    public void OnRemove(TKey key)
    {
        _keys.Remove(key);
        _uses.TryRemove(key);
    }

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        while (_uses.Count > 0)
        {
            var isFromSmall = _keys.CountOf(Small) >= _smallSize || _keys.CountOf(Main) == 0;
            var key = _keys.LastOf(isFromSmall ? Small : Main);

            if (!TryKeep(key, isFromSmall))
            {
                _uses.TryRemove(key);
                return key;
            }
        }

        throw new InvalidOperationException(CacheConstants.NoVictimMessage);
    }

    // Uses are spent or cleared each time a key is kept, so the search ends.
    private bool TryKeep(TKey key, bool isFromSmall)
    {
        _uses.TryGetValue(key, out var uses);

        if (uses <= (isFromSmall ? UsesNotEnough : 0))
        {
            Leave(key, isFromSmall);
            return false;
        }

        _keys.PlaceFirst(key, Main);
        _uses.Set(key, isFromSmall ? 0 : uses - 1);

        return true;
    }

    private void Leave(TKey key, bool isFromSmall)
    {
        if (isFromSmall)
        {
            _keys.PlaceFirst(key, Remembered);
        }
        else
        {
            _keys.Remove(key);
        }
    }
}
