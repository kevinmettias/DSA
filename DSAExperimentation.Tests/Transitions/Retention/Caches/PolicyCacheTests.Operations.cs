using DSAExperimentation.Tests.Transitions.Allocation;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The composed cache's cost in its injected policy's operations (the review's findings 7.1 and 7.3): each
// request makes a bounded number of calls on the policy it composes - a hit or a rewrite records
// one access, a new insertion records one insert and asks for one victim only when full, a removal
// records one removal - and no call on a miss. The policy's own lifecycle law is held elsewhere;
// this holds the cache to those bounds so a mutant that makes redundant policy calls fails while
// its answers stay right.
public sealed partial class PolicyCacheTests
{
    [Fact]
    public void TryGetValue_Hit_RecordsOneAccess()
    {
        var (cache, policy) = CacheOf(2);
        cache.Set("a", 1);
        var before = policy.Counter.Snapshot();

        Assert.True(cache.TryGetValue("a", out var value));
        Assert.Equal(1, value);
        Assert.Equal(new Dictionary<string, int> { [nameof(IEvictionPolicy<string>.OnAccess)] = 1 }, policy.Counter.Since(before));
    }

    [Fact]
    public void TryGetValue_Miss_MakesNoPolicyCall()
    {
        var (cache, policy) = CacheOf(2);
        var before = policy.Counter.Snapshot();

        Assert.False(cache.TryGetValue("missing", out _));
        Assert.Empty(policy.Counter.Since(before));
    }

    [Fact]
    public void Set_ExistingKey_RecordsOneAccessAndNoInsert()
    {
        var (cache, policy) = CacheOf(2);
        cache.Set("a", 1);
        var before = policy.Counter.Snapshot();

        cache.Set("a", 2);
        Assert.Equal(new Dictionary<string, int> { [nameof(IEvictionPolicy<string>.OnAccess)] = 1 }, policy.Counter.Since(before));
    }

    [Fact]
    public void Set_NewKeyUnderCapacity_RecordsOneInsert()
    {
        var (cache, policy) = CacheOf(2);
        var before = policy.Counter.Snapshot();

        cache.Set("a", 1);
        Assert.Equal(new Dictionary<string, int> { [nameof(IEvictionPolicy<string>.OnInsert)] = 1 }, policy.Counter.Since(before));
    }

    [Fact]
    public void Set_NewKeyAtCapacity_SelectsOneVictimAndRecordsOneInsert()
    {
        var (cache, policy) = CacheOf(1);
        cache.Set("a", 1);
        var before = policy.Counter.Snapshot();

        cache.Set("b", 2);
        Assert.Equal(
            new Dictionary<string, int>
            {
                [nameof(IEvictionPolicy<string>.SelectVictim)] = 1,
                [nameof(IEvictionPolicy<string>.OnInsert)] = 1,
            },
            policy.Counter.Since(before));
    }

    [Fact]
    public void Remove_PresentKey_RecordsOneRemoval()
    {
        var (cache, policy) = CacheOf(2);
        cache.Set("a", 1);
        var before = policy.Counter.Snapshot();

        Assert.True(cache.Remove("a"));
        Assert.Equal(new Dictionary<string, int> { [nameof(IEvictionPolicy<string>.OnRemove)] = 1 }, policy.Counter.Since(before));
    }

    [Fact]
    public void Remove_MissingKey_MakesNoPolicyCall()
    {
        var (cache, policy) = CacheOf(2);
        var before = policy.Counter.Snapshot();

        Assert.False(cache.Remove("missing"));
        Assert.Empty(policy.Counter.Since(before));
    }

    private static (PolicyCache<string, int, CountingPolicy> Cache, CountingPolicy Policy) CacheOf(int capacity)
    {
        var counter = new CallCounter();
        var policy = new CountingPolicy(counter);

        return (new PolicyCache<string, int, CountingPolicy>(capacity, policy), policy);
    }

    // A FIFO policy that counts the calls the cache makes on it.
    private readonly struct CountingPolicy(CallCounter counter) : IEvictionPolicy<string>
    {
        private readonly List<string> _keys = [];

        public CallCounter Counter { get; } = counter;

        public void OnAccess(string key) => Counter.Count(nameof(OnAccess));

        public void OnInsert(string key)
        {
            Counter.Count(nameof(OnInsert));
            _keys.Add(key);
        }

        public void OnRemove(string key)
        {
            Counter.Count(nameof(OnRemove));
            _keys.Remove(key);
        }

        public string SelectVictim(string newcomer)
        {
            Counter.Count(nameof(SelectVictim));
            var victim = _keys[0];
            _keys.RemoveAt(0);
            return victim;
        }
    }
}
