using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// The clock, or second chance (Corbató, 1968): keys stand in the order they came, and a use only marks
// the key, which costs a hit one write where recency order costs a splice. When room is needed the
// earliest key goes, unless it is marked: then the mark is spent and it goes to the end of the line. A hand
// going round a circle of keys does the same thing, which is where the name comes from.
//
// A struct whose state lives behind the references it holds, so a copy shares one history. Build it with
// new(): the default value holds none.
/// <summary>An eviction policy that gives up the earliest key not used since it was last passed over.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct ClockEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private const int Line = 0;

    private readonly KeyedSegments<TKey> _keys = new(1);
    private readonly Set<TKey> _used = new();

    /// <summary>Creates a policy with no key recorded.</summary>
    public ClockEvictionPolicy()
    {
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (_keys.TryFind(key, out _))
        {
            _used.TryAdd(key);
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key) => _keys.PlaceFirst(key, Line);

    /// <inheritdoc/>
    public void OnRemove(TKey key)
    {
        _keys.Remove(key);
        _used.TryRemove(key);
    }

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_keys.Count == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        // Each key passed over loses its mark, so the line is gone round at most once.
        while (_used.TryRemove(_keys.LastOf(Line)))
        {
            _keys.PlaceFirst(_keys.LastOf(Line), Line);
        }

        return _keys.TakeLast(Line);
    }
}
