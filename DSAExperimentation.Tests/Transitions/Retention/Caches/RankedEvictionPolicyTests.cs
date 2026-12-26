using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The ranked policy on its own, ranking by uses: the victim is the key under the least (count, tick) rank, a use reranks
// a key one count higher, a removed key's rank leaves the set, and a policy holding no rank refuses to name a key. The contract
// and lifecycle suites hold it inside the cache.
public sealed partial class RankedEvictionPolicyTests
{
    [Fact]
    public void SelectVictim_EqualCounts_IsTheLeastRecent() => Assert.Equal(1, Inserted(new(), 1, 2).SelectVictim(newcomer: 100));

    [Fact]
    public void OnAccess_TheLeastRecent_MakesTheOtherTheVictim()
    {
        var policy = Inserted(new(), 1, 2);

        policy.OnAccess(1);

        Assert.Equal(2, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void OnRemove_AKey_TakesItsRankOutOfTheSet()
    {
        var ranks = new AvlTree<(long Count, long Tick)>();
        var policy = Inserted(ranks, 1, 2);

        policy.OnRemove(1);

        Assert.Equal(1, ranks.Count);
    }

    [Fact]
    public void OnInsert_AfterEveryKeyLeft_IsTheOnlyVictim()
    {
        var policy = Inserted(new(), 1);
        policy.SelectVictim(newcomer: 100);

        policy.OnInsert(5);

        Assert.Equal(5, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void SelectVictim_NoKeyHeld_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => new RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>(new()).SelectVictim(newcomer: 100));

    [Fact]
    public void Constructor_ASetHoldingARank_Throws()
    {
        var ranks = new AvlTree<(long Count, long Tick)>();
        ranks.Insert((1, 0));

        Assert.Throws<ArgumentException>(() => new RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>(ranks));
    }

    private static RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount> Inserted(AvlTree<(long Count, long Tick)> ranks, params int[] keys)
    {
        var policy = new RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>(ranks);

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }
}
