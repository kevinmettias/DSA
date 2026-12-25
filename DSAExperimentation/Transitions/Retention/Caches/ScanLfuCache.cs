namespace DSAExperimentation.Transitions.Retention.Caches;

// Least frequently used with nothing but arrays (program S; the problem-minimal arm of LFU eviction): parallel arrays of
// keys, values, use counts and last-use ticks, every lookup a scan of the occupied slots and every eviction a scan for
// the fewest uses, the least recent among equals - O(capacity) a call, with no map, bucket or list.
/// <summary>A cache of positive fixed capacity, kept in scanned arrays, that evicts the least frequently used entry.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
public sealed class ScanLfuCache<TKey, TValue> : ICache<TKey, TValue>
{
    // The slot SlotOf reports for a key the cache does not hold.
    private const int NotHeld = -1;

    private readonly TKey[] _keys;
    private readonly TValue[] _values;
    private readonly int[] _uses;
    private readonly long[] _lastUse;
    private long _tick;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Creates an empty cache of a given capacity.</summary>
    /// <param name="capacity">The most entries the cache may hold, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    public ScanLfuCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, CacheConstants.InvalidCapacityMessage);
        }

        (_keys, _values, _uses, _lastUse) = (new TKey[capacity], new TValue[capacity], new int[capacity], new long[capacity]);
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

        Use(slot);
        value = _values[slot];
        return true;
    }

    /// <inheritdoc/>
    public void Set(TKey key, TValue value)
    {
        var slot = SlotOf(key);

        if (slot != NotHeld)
        {
            _values[slot] = value;
            Use(slot);
            return;
        }

        slot = FreeSlot();
        (_keys[slot], _values[slot], _uses[slot], _lastUse[slot]) = (key, value, 1, ++_tick);
    }

    // The next unoccupied slot, or the least frequently used one, the least recent among equals, when every slot is
    // occupied.
    private int FreeSlot()
    {
        if (Count < _keys.Length)
        {
            return Count++;
        }

        var least = 0;

        for (var slot = 1; slot < Count; slot++)
        {
            if (IsLessUsed(slot, least))
            {
                least = slot;
            }
        }

        return least;
    }

    private bool IsLessUsed(int slot, int other)
    {
        if (_uses[slot] != _uses[other])
        {
            return _uses[slot] < _uses[other];
        }

        return _lastUse[slot] < _lastUse[other];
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

    private void Use(int slot)
    {
        _uses[slot]++;
        _lastUse[slot] = ++_tick;
    }
}
