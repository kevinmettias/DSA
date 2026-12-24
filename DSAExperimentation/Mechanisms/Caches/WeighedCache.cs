using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// The cache with every choice open: what leaves (eviction), what may enter (admission) and what fills it
// (weight). PolicyCache is the case that lets all in and counts entries, and stays, since it needs neither
// the weights kept beside the values nor the loop that evicts; the two agree on that case.
//
// It is no ICache, whose Set promises that the value is stored: an entry may be refused, or be heavier than
// the whole cache, or, rewritten heavier, be the very one its policy gives up. TrySet says which it was.
/// <summary>A cache of bounded weight, composed of an eviction policy, an admission policy and a weight.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
/// <typeparam name="TEviction">Chooses what leaves, several in a row if need be.</typeparam>
/// <typeparam name="TAdmission">Chooses what may enter.</typeparam>
/// <typeparam name="TWeight">Weighs an entry.</typeparam>
public sealed class WeighedCache<TKey, TValue, TEviction, TAdmission, TWeight>
    where TKey : notnull
    where TEviction : struct, IVictimSequence<TKey>
    where TAdmission : struct, IAdmissionPolicy<TKey>
    where TWeight : struct, IEntryWeight<TKey, TValue>
{
    private readonly HashMap<TKey, (TValue Value, long Weight)> _entries = new();
    private readonly TWeight _weight;

    // Not readonly: a call through a readonly field of a generic struct type copies the struct first.
    private TEviction _eviction;
    private TAdmission _admission;

    /// <summary>The most the entries may weigh together.</summary>
    public long Capacity { get; }

    /// <summary>What the entries weigh together, never more than <see cref="Capacity"/>.</summary>
    public long Weight { get; private set; }

    /// <summary>The number of entries the cache holds.</summary>
    public int Count => _entries.Count;

    /// <summary>Creates an empty cache.</summary>
    /// <param name="capacity">The most its entries may weigh together, at least 1.</param>
    /// <param name="eviction">Chooses what leaves; it must know no key yet and serve this cache alone.</param>
    /// <param name="admission">Chooses what may enter.</param>
    /// <param name="weight">Weighs an entry.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    public WeighedCache(long capacity, TEviction eviction, TAdmission admission = default, TWeight weight = default)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, CacheConstants.InvalidCapacityMessage);
        }

        Capacity = capacity;
        _eviction = eviction;
        _admission = admission;
        _weight = weight;
    }

    /// <summary>Looks up a key, counting a hit as a use the eviction policy sees.</summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The cached value when the key is present; otherwise the default value.</param>
    /// <returns>True when the key is cached; false, changing nothing, when it is not.</returns>
    public bool TryGetValue(TKey key, out TValue value)
    {
        var isHeld = _entries.TryGetValue(key, out var entry);
        value = entry.Value;

        if (isHeld)
        {
            _eviction.OnAccess(key);
        }

        return isHeld;
    }

    /// <summary>
    /// Offers a value under a key. A key already held is rewritten, a use of that entry; a new one enters if
    /// the admission policy lets it, and entries leave until there is room.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    /// <returns>Whether the cache now holds the value; when not, it holds nothing under the key.</returns>
    public bool TrySet(TKey key, TValue value)
    {
        var weight = _weight.Of(key, value);
        ArgumentOutOfRangeException.ThrowIfNegative(weight);

        if (weight > Capacity)
        {
            Remove(key);
            return false;
        }

        if (!_entries.TryGetValue(key, out var old))
        {
            return TryEnter(key, value, weight);
        }

        _entries.Set(key, (value, weight));
        _eviction.OnAccess(key);
        Weight += weight - old.Weight;
        EvictDownTo(Capacity, key);

        return _entries.TryGetValue(key, out _);
    }

    /// <summary>Removes a key's entry.</summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>True when the key was cached and is now removed; false, changing nothing, when it was not.</returns>
    public bool Remove(TKey key)
    {
        if (!_entries.TryGetValue(key, out var entry))
        {
            return false;
        }

        Forget(key, entry.Weight);
        _eviction.OnRemove(key);

        return true;
    }

    private bool TryEnter(TKey key, TValue value, long weight)
    {
        if (!_admission.Admits(key, weight))
        {
            return false;
        }

        EvictDownTo(Capacity - weight, key);
        _entries.Set(key, (value, weight));
        _eviction.OnInsert(key);
        Weight += weight;

        return true;
    }

    private void EvictDownTo(long weight, TKey newcomer)
    {
        while (Weight > weight)
        {
            var victim = _eviction.SelectVictim(newcomer);
            _entries.TryGetValue(victim, out var entry);
            Forget(victim, entry.Weight);
        }
    }

    private void Forget(TKey key, long weight)
    {
        _entries.TryRemove(key);
        Weight -= weight;
    }
}
