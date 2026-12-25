namespace DSAExperimentation.Transitions.Retention.Caches;

// W5 online algorithms: paging against Belady's offline optimum (LRU/FIFO/LFU/marking),
// move-to-front against an exact permutation-DP list-update oracle, break-even ski rental,
// double-coverage and work-function k-server on a line, secretary threshold selection and
// multiplicative-weights experts. Each strategy is checked against its offline reference.
/// <summary>Paging strategies and the offline Belady fault oracle.</summary>
public static class PagingAlgorithms
{
    /// <summary>Optimal paging faults by Belady's farthest-in-future eviction.</summary>
    /// <param name="requests">The request sequence.</param>
    /// <param name="cacheSize">The cache capacity.</param>
    /// <returns>The minimum fault count.</returns>
    public static int Belady(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.Belady);

    /// <summary>Least-recently-used paging faults.</summary>
    public static int LeastRecentlyUsed(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.LeastRecentlyUsed);

    /// <summary>First-in-first-out paging faults.</summary>
    public static int FirstInFirstOut(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.FirstInFirstOut);

    /// <summary>Least-frequently-used paging faults.</summary>
    public static int LeastFrequentlyUsed(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.LeastFrequentlyUsed);

    /// <summary>Marking/second-chance paging faults.</summary>
    public static int Marking(IReadOnlyList<int> requests, int cacheSize)
    {
        var cache = new List<int>();
        var marked = new HashSet<int>();
        var faults = 0;

        foreach (var request in requests)
        {
            if (cache.Contains(request))
            {
                marked.Add(request);
                continue;
            }

            faults++;

            if (cache.Count == cacheSize)
            {
                var evict = cache.FirstOrDefault(page => !marked.Contains(page));

                if (cache.All(marked.Contains))
                {
                    marked.Clear();
                    evict = cache[0];
                }

                cache.Remove(evict);
                marked.Remove(evict);
            }

            cache.Add(request);
            marked.Add(request);
        }

        return faults;
    }

    private enum Eviction { Belady, LeastRecentlyUsed, FirstInFirstOut, LeastFrequentlyUsed }

    private static int Simulate(IReadOnlyList<int> requests, int cacheSize, Eviction kind)
    {
        var cache = new HashSet<int>();
        var lastUsed = new Dictionary<int, int>();
        var inserted = new Dictionary<int, int>();
        var frequency = new Dictionary<int, int>();
        var faults = 0;

        for (var index = 0; index < requests.Count; index++)
        {
            var request = requests[index];

            if (cache.Contains(request))
            {
                lastUsed[request] = index;
                frequency[request]++;
                continue;
            }

            faults++;

            if (cache.Count == cacheSize)
            {
                var victim = cache
                    .OrderByDescending(page => kind == Eviction.Belady ? NextUse(requests, index, page) : 0)
                    .ThenBy(page => kind == Eviction.LeastRecentlyUsed ? lastUsed[page]
                        : kind == Eviction.FirstInFirstOut ? inserted[page] : frequency[page])
                    .First();
                cache.Remove(victim);
                lastUsed.Remove(victim);
                inserted.Remove(victim);
                frequency.Remove(victim);
            }

            cache.Add(request);
            lastUsed[request] = index;
            inserted[request] = index;
            frequency[request] = 1;
        }

        return faults;
    }

    private static int NextUse(IReadOnlyList<int> requests, int current, int page)
    {
        for (var index = current + 1; index < requests.Count; index++)
        {
            if (requests[index] == page)
            {
                return index;
            }
        }

        return int.MaxValue;
    }
}
