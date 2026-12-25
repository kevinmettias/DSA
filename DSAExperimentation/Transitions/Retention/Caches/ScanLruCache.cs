namespace DSAExperimentation.Transitions.Retention.Caches;

// Least recently used with nothing but arrays (program S; the problem-minimal arm of LRU eviction): parallel arrays of
// keys, values and last-use ticks, every lookup a scan of the occupied slots and every eviction a scan for the least
// tick - O(capacity) a call, with no map and no list. It wins while the capacity is a handful, and the benchmark says
// where that stops.
/// <summary>A cache of positive fixed capacity, kept in scanned arrays, that evicts the least recently used entry.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
public sealed class ScanLruCache<TKey, TValue> : ICache<TKey, TValue>
{
    // The slot SlotOf reports for a key the cache does not hold.
    private const int NotHeld = -1;

    private readonly TKey[] _keys;
    private readonly TValue[] _values;
    private readonly long[] _lastUse;
    private long _tick;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Creates an empty cache of a given capacity.</summary>
    /// <param name="capacity">The most entries the cache may hold, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    public ScanLruCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, CacheConstants.InvalidCapacityMessage);
        }

        (_keys, _values, _lastUse) = (new TKey[capacity], new TValue[capacity], new long[capacity]);
    }

    /// <inheritdoc/>
    public bool TryGetValue(TKey key, out TValue value)
    {
        var slot = SlotOf(key);

        if (slot == NotHeld)
        {
            // presumption: allow -- value is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            value = default!;
            return false;
        }

        _lastUse[slot] = ++_tick;
        value = _values[slot];
        return true;
    }

    /// <inheritdoc/>
    public void Set(TKey key, TValue value)
    {
        var slot = SlotOf(key);

        if (slot == NotHeld)
        {
            slot = FreeSlot();
        }

        (_keys[slot], _values[slot], _lastUse[slot]) = (key, value, ++_tick);
    }

    // The next unoccupied slot, or the least recently used one when every slot is occupied.
    private int FreeSlot()
    {
        if (Count < _keys.Length)
        {
            return Count++;
        }

        var least = 0;

        for (var slot = 1; slot < Count; slot++)
        {
            if (_lastUse[slot] < _lastUse[least])
            {
                least = slot;
            }
        }

        return least;
    }

    private int SlotOf(TKey key)
    {
        for (var slot = 0; slot < Count; slot++)
        {
            if (EqualityComparer<TKey>.Default.Equals(_keys[slot], key))
            {
                return slot;
            }
        }

        return NotHeld;
    }
}
