namespace DSAExperimentation.Transitions.Retention.Caches;

// A cache of nothing but arrays (program S; the problem-minimal arm of LRU and LFU eviction): parallel arrays of keys,
// values and ranks, every lookup a scan of the occupied slots and every eviction a scan for the least rank - O(capacity)
// a call, with no map, list or bucket. It wins while the capacity is a handful, and the benchmark says where that stops.
/// <summary>A small cache that scans arrays for its keys and for the least rank.</summary>
/// <typeparam name="TKey">The keys.</typeparam>
/// <typeparam name="TValue">The values.</typeparam>
/// <typeparam name="TRank">The ranks.</typeparam>
/// <typeparam name="TRanking">What a use does to a key's rank: <see cref="LastUse"/>, <see cref="UseCount"/>, <see cref="Arrival"/>.</typeparam>
public sealed class ScanCache<TKey, TValue, TRank, TRanking> : ICache<TKey, TValue>
    where TRank : IComparable<TRank>
    where TRanking : struct, IUseRanking<TRank>
{
    // The slot SlotOf reports for a key the cache does not hold.
    private const int NotHeld = -1;

    private readonly TKey[] _keys;
    private readonly TValue[] _values;
    private readonly TRank[] _ranks;
    private long _tick;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Makes an empty cache.</summary>
    /// <param name="capacity">How many entries it holds, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">The capacity is below 1.</exception>
    public ScanCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, CacheConstants.InvalidCapacityMessage);
        }

        (_keys, _values, _ranks) = (new TKey[capacity], new TValue[capacity], new TRank[capacity]);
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

        _ranks[slot] = TRanking.Used(_ranks[slot], _tick++);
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
            _ranks[slot] = TRanking.Used(_ranks[slot], _tick++);
            return;
        }

        slot = FreeSlot();
        (_keys[slot], _values[slot], _ranks[slot]) = (key, value, TRanking.Added(_tick++));
    }

    // The next unoccupied slot, or the one with the least rank when every slot is occupied.
    private int FreeSlot()
    {
        if (Count < _keys.Length)
        {
            return Count++;
        }

        var least = 0;

        for (var slot = 1; slot < Count; slot++)
        {
            if (_ranks[slot].CompareTo(_ranks[least]) < 0)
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
