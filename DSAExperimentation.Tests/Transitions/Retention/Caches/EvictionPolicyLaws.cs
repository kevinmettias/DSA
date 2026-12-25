using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// What every policy with a memory owes a cache, checked for each in its own test class: it follows its
// paper's rule, held against a slow model of it; it names only keys the cache holds; it can be emptied one
// victim at a time; and it hits no more often than a cache that knows the future.
internal static class EvictionPolicyLaws
{
    private const int Seed = 1724;

    // One key asked for of a full or filling cache: the key given up for it, if any.
    internal interface IPaperRule
    {
        int? Request(int key);
    }

    /// <summary>The policy gives up what the rule gives up, request by request.</summary>
    public static void FollowsItsPaper<TPolicy>(Func<int, TPolicy> create, Func<int, IPaperRule> rule)
        where TPolicy : struct, IEvictionPolicy<int>
    {
        foreach (var capacity in new[] { 1, 2, 3, 5, 10, 23 })
        {
            foreach (var trace in Traces(capacity))
            {
                var victims = new List<int>();
                var cache = new PolicyCache<int, int, Recorder<TPolicy>>(capacity, new(create(capacity), victims));
                var model = rule(capacity);

                foreach (var key in trace)
                {
                    victims.Clear();
                    Request(cache, key);
                    var expected = model.Request(key);
                    Assert.Equal(expected is { } victim ? [victim] : [], victims);
                }
            }
        }
    }

    /// <summary>Under sets, reads and removals only a held key is ever named, and never the newcomer.</summary>
    public static void NamesOnlyHeldKeys<TPolicy>(Func<int, TPolicy> create)
        where TPolicy : struct, IVictimSequence<int>
    {
        foreach (var capacity in new[] { 1, 2, 4, 9 })
        {
            var policy = create(capacity);
            var held = new HashSet<int>();
            var random = new Random(Seed + capacity);

            for (var step = 0; step < 6000; step++)
            {
                var key = random.Next(3 * capacity);
                var isHeld = held.Contains(key);

                if (isHeld && random.Next(4) == 0)
                {
                    policy.OnRemove(key);
                    held.Remove(key);
                }
                else if (isHeld)
                {
                    policy.OnAccess(key);
                }
                else
                {
                    if (held.Count == capacity)
                    {
                        Assert.True(held.Remove(policy.SelectVictim(key)));
                    }

                    policy.OnInsert(key);
                    held.Add(key);
                }
            }

            // Asked for victims in a row, it gives up each held key once and then has none.
            while (held.Count > 0)
            {
                Assert.True(held.Remove(policy.SelectVictim(newcomer: -1)));
            }

            Assert.Throws<InvalidOperationException>(() => policy.SelectVictim(newcomer: -1));
        }
    }

    /// <summary>No trace is answered more often than the clairvoyant rule answers it.</summary>
    public static void HitsNoMoreThanForesight<TPolicy>(Func<int, TPolicy> create)
        where TPolicy : struct, IEvictionPolicy<int>
    {
        foreach (var capacity in new[] { 1, 3, 10, 40 })
        {
            Assert.All(Traces(capacity), trace => Assert.InRange(Hits(create, capacity, trace), 0, CacheReadings.MostHits(trace, capacity)));
        }
    }

    /// <summary>Counts how many keys of a well-used set are still held after a scan of keys asked for once.</summary>
    public static int KeptThroughAScan<TPolicy>(Func<int, TPolicy> create)
        where TPolicy : struct, IEvictionPolicy<int>
    {
        const int Capacity = 100, Wanted = 40;
        var cache = new PolicyCache<int, int, TPolicy>(Capacity, create(Capacity));

        // Uses of the set are spread among enough other keys that it leaves and comes back once.
        foreach (var round in Enumerable.Range(0, 30))
        {
            foreach (var key in Enumerable.Range(0, Wanted).Concat(Enumerable.Range(1000 + (round * 40), 40)))
            {
                Request(cache, key);
            }
        }

        foreach (var key in Enumerable.Range(10_000, 5 * Capacity))
        {
            Request(cache, key);
        }

        return Enumerable.Range(0, Wanted).Count(key => cache.TryGetValue(key, out _));
    }

    /// <summary>Counts the hits of a policy on a trace.</summary>
    public static int Hits<TPolicy>(Func<int, TPolicy> create, int capacity, IReadOnlyList<int> trace)
        where TPolicy : struct, IEvictionPolicy<int> =>
        CacheReadings.HitsOf<PolicyCache<int, int, TPolicy>, int, int>(new(capacity, create(capacity)), trace, key => key);

    /// <summary>A loop over one key more than half as many again as fit, which recency never hits.</summary>
    public static int[] Loop(int capacity) => [.. Enumerable.Range(0, 40 * capacity).Select(index => index % (capacity + 1 + (capacity / 2)))];

    // Even use, use by popularity, a loop too long to fit, and favorites that change now and then.
    private static int[][] Traces(int capacity)
    {
        var random = new Random(Seed);
        const int Length = 3000;

        return
        [
            [.. Enumerable.Range(0, Length).Select(_ => random.Next(2 * capacity + 1))],
            [.. Enumerable.Range(0, Length).Select(_ => (int)(4 * capacity * Math.Pow(random.NextDouble(), 3)))],
            Loop(capacity),
            [.. Enumerable.Range(0, Length).Select(index => (index / 500 * capacity) + random.Next(random.Next(1, 3 * capacity + 1)))],
        ];
    }

    private static void Request<TPolicy>(PolicyCache<int, int, TPolicy> cache, int key)
        where TPolicy : struct, IEvictionPolicy<int>
    {
        if (!cache.TryGetValue(key, out _))
        {
            cache.Set(key, key);
        }
    }

    private readonly struct Recorder<TPolicy>(TPolicy policy, List<int> victims) : IEvictionPolicy<int>
        where TPolicy : struct, IEvictionPolicy<int>
    {
        public void OnAccess(int key) => policy.OnAccess(key);

        public void OnInsert(int key) => policy.OnInsert(key);

        public void OnRemove(int key) => policy.OnRemove(key);

        public int SelectVictim(int newcomer)
        {
            victims.Add(policy.SelectVictim(newcomer));
            return victims[^1];
        }
    }
}
