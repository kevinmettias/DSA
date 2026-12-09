namespace DSAExperimentation.Mechanisms.Caches;

// The consumer the cache contract is written for (program S), kept beside the caches because the Algorithms tier may
// not read Mechanisms: a read-through cache replaying a trace of requests (LC
// 146, LRU cache, when the cache evicts by recency) - each request a lookup, a miss loading the value and setting it -
// written once against ICache and run unchanged over the dedicated linked cache, the policy cache under the linked
// order and under stamps in any ordered set, and the scanned arrays.
/// <summary>Readings of a request trace that rely on the cache contract alone.</summary>
public static class CacheReadings
{
    /// <summary>How many requests a read-through cache answers without loading.</summary>
    /// <typeparam name="TCache">The cache, which the requests pass through.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The cached value type.</typeparam>
    /// <param name="cache">The cache.</param>
    /// <param name="requests">The keys requested, in order.</param>
    /// <param name="load">What a miss loads for a key.</param>
    /// <returns>The number of requests found in the cache.</returns>
    public static int HitsOf<TCache, TKey, TValue>(TCache cache, IReadOnlyList<TKey> requests, Func<TKey, TValue> load)
        where TCache : ICache<TKey, TValue>
    {
        ArgumentNullException.ThrowIfNull(requests);
        ArgumentNullException.ThrowIfNull(load);
        var hits = 0;

        foreach (var key in requests)
        {
            if (cache.TryGetValue(key, out _))
            {
                hits++;
            }
            else
            {
                cache.Set(key, load(key));
            }
        }

        return hits;
    }
}
