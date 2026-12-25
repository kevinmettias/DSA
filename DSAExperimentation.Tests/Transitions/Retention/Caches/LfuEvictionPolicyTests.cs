using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The bucket policy on its own: the victim has the fewest uses, the least recent among equals; a removal that empties
// the least count leaves the next count's key to be named; and a policy holding no key refuses to name one. The
// contract and lifecycle suites hold it inside the cache.
public sealed partial class LfuEvictionPolicyTests
{
    [Fact]
    public void SelectVictim_EqualCounts_IsTheLeastRecent() => Assert.Equal(1, Inserted(1, 2).SelectVictim(newcomer: 100));

    [Fact]
    public void OnAccess_TheLeastRecent_MakesTheOtherTheVictim()
    {
        var policy = Inserted(1, 2);

        policy.OnAccess(1);

        Assert.Equal(2, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void OnRemove_TheLeastCountsOnlyKey_LeavesTheNextCountsKeyToBeNamed()
    {
        var policy = Inserted(1, 2);
        policy.OnAccess(2);

        policy.OnRemove(1);

        Assert.Equal(2, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void OnInsert_AfterTheLeastCountMovedUp_BringsItBackToOne()
    {
        var policy = OneKeyUsedTwiceAfterTheLeastMovedUp();

        policy.OnInsert(7);

        Assert.Equal(7, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void SelectVictim_NoKeyHeld_IsRefused() => Assert.Throws<InvalidOperationException>(() => new LfuEvictionPolicy<int>().SelectVictim(newcomer: 100));

    // A victim search that moved the least count up to two, then key 8 inserted and used once more: a policy that
    // left the least count at two would name 8 before any key used once.
    private static LfuEvictionPolicy<int> OneKeyUsedTwiceAfterTheLeastMovedUp()
    {
        var policy = Inserted(1, 2);
        policy.OnAccess(2);
        policy.OnRemove(1);
        policy.SelectVictim(newcomer: 100);
        policy.OnInsert(8);
        policy.OnAccess(8);

        return policy;
    }

    private static LfuEvictionPolicy<int> Inserted(params int[] keys)
    {
        var policy = new LfuEvictionPolicy<int>();

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }
}
