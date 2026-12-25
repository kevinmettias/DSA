using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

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

    // Belady's rule (1966): give up the entry whose next use is furthest away. It needs the whole trace
    // beforehand, so no policy can follow it, and none that stores what it misses can hit more often.
    /// <summary>The most requests any cache could answer without loading, were the trace known in advance.</summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <param name="requests">The keys requested, in order.</param>
    /// <param name="capacity">The most entries held at once, at least 1.</param>
    /// <returns>The number of hits, a bound for every eviction policy.</returns>
    public static int MostHits<TKey>(IReadOnlyList<TKey> requests, int capacity)
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(requests);
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        var nextUses = NextUses(requests);
        var held = new AvlTree<int>();
        var hits = 0;

        // An entry is known by its next use, which no two share; one never used again gets a place past the end.
        for (var now = 0; now < requests.Count; now++)
        {
            if (held.TryDelete(now))
            {
                hits++;
            }
            else if (held.Count == capacity)
            {
                held.TryGetMaximum(out var furthest);
                held.TryDelete(furthest);
            }

            held.Insert(nextUses[now]);
        }

        return hits;
    }

    private static int[] NextUses<TKey>(IReadOnlyList<TKey> requests)
        where TKey : notnull
    {
        var nextUses = new int[requests.Count];
        var soonest = new HashMap<TKey, int>();

        for (var now = requests.Count - 1; now >= 0; now--)
        {
            nextUses[now] = soonest.TryGetValue(requests[now], out var next) ? next : requests.Count + now;
            soonest.Set(requests[now], now);
        }

        return nextUses;
    }
}
