using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// MRU's rule against the policy contract and against PolicyCache: the victim is the most recently
// used key, a read or a rewrite is a use, and the policy is the same one the cache composed.
public sealed partial class MruEvictionPolicyTests
{
    [Fact]
    public void SelectVictim_AnEmptyPolicy_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new MruEvictionPolicy<int>().SelectVictim(newcomer: 100));

    [Fact]
    public void SelectVictim_WithNoUses_GivesUpTheNewestInsertFirst()
    {
        var policy = PolicyAfterInserting(1, 2, 3);

        Assert.Equal(3, policy.SelectVictim(newcomer: 100));
        Assert.Equal(2, policy.SelectVictim(newcomer: 100));
        Assert.Equal(1, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void SelectVictim_AUsedKey_BecomesTheVictim()
    {
        var policy = PolicyAfterUsing(1, 2, used: 1);

        Assert.Equal(1, policy.SelectVictim(newcomer: 100));
        Assert.Equal(2, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void SelectVictim_AKeyThePolicyNeverSaw_ChangesNothing()
    {
        var policy = new MruEvictionPolicy<int>();
        policy.OnInsert(1);
        policy.OnAccess(99);

        Assert.Equal(1, policy.SelectVictim(newcomer: 100));
    }

    private static MruEvictionPolicy<int> PolicyAfterInserting(params int[] keys)
    {
        var policy = new MruEvictionPolicy<int>();

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }

    private static MruEvictionPolicy<int> PolicyAfterUsing(int first, int second, int used)
    {
        var policy = PolicyAfterInserting(first, second);
        policy.OnAccess(used);
        return policy;
    }
}
