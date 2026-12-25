using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The review's policy/implementation seam, third shipped policy: random eviction with injected
// randomness. The laws are the cache's capacity invariant and "the victim is one the cache held".
public sealed partial class RandomEvictionPolicyTests
{
    [Fact]
    public void Compose_IntoTheCache_EvictsOneHeldKeyAndKeepsTheOthers()
    {
        var cache = new PolicyCache<string, int, RandomEvictionPolicy<string>>(2, new RandomEvictionPolicy<string>(new Random(20261205)));
        cache.Set("a", 1);
        cache.Set("b", 2);
        cache.Set("c", 3);

        Assert.Equal(2, cache.Count);
        Assert.True(cache.TryGetValue("c", out _));

        var survivors = new[] { "a", "b" }.Count(key => cache.TryGetValue(key, out _));
        Assert.Equal(1, survivors);
    }

    [Fact]
    public void SelectVictim_ForgetsOnlyTheChosenKey()
    {
        var policy = new RandomEvictionPolicy<string>(new Random(7));
        policy.OnInsert("a");
        policy.OnInsert("b");
        policy.OnInsert("c");

        var victim = policy.SelectVictim(newcomer: "z");
        var remaining = new List<string>();
        while (true)
        {
            try
            {
                remaining.Add(policy.SelectVictim(newcomer: "z"));
            }
            catch (InvalidOperationException)
            {
                break;
            }
        }

        Assert.DoesNotContain(victim, remaining);
        Assert.Equal(3, remaining.Count + 1);
        Assert.Equal(["a", "b", "c"], remaining.Concat([victim]).OrderBy(key => key));
    }

    [Fact]
    public void SelectVictim_EmptyPolicy_Throws()
    {
        var policy = new RandomEvictionPolicy<string>(new Random(1));

        Assert.Throws<InvalidOperationException>(() => policy.SelectVictim(newcomer: "z"));
    }

    [Fact]
    public void RepeatedInserts_KeepTheCapacityAndThePresentKeys()
    {
        var cache = new PolicyCache<int, int, RandomEvictionPolicy<int>>(3, new RandomEvictionPolicy<int>(new Random(99)));

        for (var key = 0; key < 20; key++)
        {
            cache.Set(key, key);
            Assert.True(cache.Count <= 3);
        }

        Assert.Equal(3, cache.Count);
    }
}
