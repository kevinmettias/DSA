using DSAExperimentation.Mechanisms.Caches;

namespace DSAExperimentation.Tests.Mechanisms.Caches;

// The linked policy on its own: the victim is the key least recently inserted or used, a removed key is never named,
// and a policy holding no key refuses to name one. The contract and lifecycle suites hold it inside the cache.
public sealed partial class LruEvictionPolicyTests
{
    [Fact]
    public void SelectVictim_AfterInserts_IsTheEarliest()
    {
        var policy = Inserted(1, 2, 3);

        Assert.Equal(1, policy.SelectVictim());
    }

    [Fact]
    public void OnAccess_TheEarliest_MakesTheNextTheVictim()
    {
        var policy = Inserted(1, 2, 3);

        policy.OnAccess(1);

        Assert.Equal(2, policy.SelectVictim());
    }

    [Fact]
    public void OnRemove_TheEarliest_IsNeverNamed()
    {
        var policy = Inserted(1, 2, 3);

        policy.OnRemove(1);

        Assert.Equal(2, policy.SelectVictim());
    }

    [Fact]
    public void OnInsert_AfterEveryKeyLeft_IsTheOnlyVictim()
    {
        var policy = Inserted(1);
        policy.SelectVictim();

        policy.OnInsert(5);

        Assert.Equal(5, policy.SelectVictim());
    }

    [Fact]
    public void SelectVictim_NoKeyHeld_IsRefused() => Assert.Throws<InvalidOperationException>(() => new LruEvictionPolicy<int>().SelectVictim());

    private static LruEvictionPolicy<int> Inserted(params int[] keys)
    {
        var policy = new LruEvictionPolicy<int>();

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }
}
