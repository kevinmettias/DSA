using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// The review's cache composition (the architecture review of 2026-12-04, its Mechanisms family):
// storage and the capacity invariant live here, the eviction choice lives in the injected policy.
// The specialized LruCache and LfuCache stay as the measured fast paths; this is the extensible form
// that lets a policy the library does not ship (FIFO, random, TTL-aware) be composed without a new
// cache type.
//
// A hash map plus a policy, no linked list of its own: the order a policy needs is the policy's
// business, which is what keeps this cache independent of any one eviction rule.
//
// The policy must start recording no key and belong to this cache alone (the audit after the
// 2026-12-09 review): a key it already recorded would be named as a victim the cache does not hold.
// IEvictionPolicy exposes no count, so this requirement is stated rather than checked; the policies
// built over an ordered set check that set's emptiness themselves.
/// <summary>
/// A fixed-capacity key-value cache whose eviction policy is composed in rather than built in.
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
/// <typeparam name="TPolicy">The eviction policy, a struct composed in at compile time.</typeparam>
public sealed class PolicyCache<TKey, TValue, TPolicy> : ICache<TKey, TValue>
    where TKey : notnull
    where TPolicy : struct, IEvictionPolicy<TKey>
{
    private readonly HashMap<TKey, TValue> _values = new();
    private readonly int _capacity;

    // Not readonly: a call through a readonly field of a generic struct type copies the struct first.
    private TPolicy _eviction;

    /// <summary>The number of entries the cache holds, never more than its capacity.</summary>
    public int Count => _values.Count;

    /// <summary>Creates a cache of a given capacity over an eviction policy.</summary>
    /// <param name="capacity">The most entries the cache may hold, at least 1.</param>
    /// <param name="eviction">The policy that names the entry to give up when the cache is full.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    public PolicyCache(int capacity, TPolicy eviction)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, CacheConstants.InvalidCapacityMessage);
        }

        _capacity = capacity;
        _eviction = eviction;
    }

    /// <summary>Looks up a key, counting a hit as a use the eviction policy sees.</summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The cached value when the key is present; otherwise the default value.</param>
    /// <returns>True when the key is cached; false, changing nothing, when it is not.</returns>
    public bool TryGetValue(TKey key, out TValue value)
    {
        if (!_values.TryGetValue(key, out value))
        {
            // presumption: allow -- value is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            value = default!;
            return false;
        }

        _eviction.OnAccess(key);
        return true;
    }

    /// <summary>Removes a key's entry, telling the eviction policy to forget the key.</summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>True when the key was cached and is now removed; false, changing nothing, when it was not.</returns>
    public bool Remove(TKey key)
    {
        if (!_values.TryRemove(key))
        {
            return false;
        }

        _eviction.OnRemove(key);
        return true;
    }

    /// <summary>
    /// Stores a value under a key as a use of that entry, first evicting one entry when the key is new and
    /// the cache is full.
    /// </summary>
    /// <param name="key">The key to store under.</param>
    /// <param name="value">The value to store, replacing any value already cached under the key.</param>
    public void Set(TKey key, TValue value)
    {
        if (_values.TryGetValue(key, out _))
        {
            _values.Set(key, value);
            _eviction.OnAccess(key);
            return;
        }

        if (_values.Count == _capacity)
        {
            _values.TryRemove(_eviction.SelectVictim(key));
        }

        _values.Set(key, value);
        _eviction.OnInsert(key);
    }
}
