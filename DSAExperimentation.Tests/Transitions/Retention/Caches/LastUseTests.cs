using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The ranked policy on its own, ranking by the last use: the victim is the key under the least stamp, a use restamps a key past every other,
// a removed key's stamp leaves the set, and a policy holding no stamp refuses to name a key. The contract and
// lifecycle suites hold it inside the cache.
public sealed partial class LastUseTests
{
    [Fact]
    public void SelectVictim_AfterInserts_IsTheEarliest() => Assert.Equal(1, Inserted(1, 2, 3).SelectVictim(newcomer: 100));

    [Fact]
    public void OnAccess_TheEarliest_MakesTheNextTheVictim()
    {
        var policy = Inserted(1, 2, 3);

        policy.OnAccess(1);

        Assert.Equal(2, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void OnRemove_TheEarliest_TakesItsStampOutOfTheSet()
    {
        var stamps = new AvlTree<long>();
        var policy = Inserted(stamps, 1, 2);

        policy.OnRemove(1);

        Assert.Equal(1, stamps.Count);
    }

    [Fact]
    public void OnInsert_AfterEveryKeyLeft_IsTheOnlyVictim()
    {
        var policy = Inserted(1);
        policy.SelectVictim(newcomer: 100);

        policy.OnInsert(5);

        Assert.Equal(5, policy.SelectVictim(newcomer: 100));
    }

    [Fact]
    public void SelectVictim_NoKeyHeld_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => new RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>(new AvlTree<long>()).SelectVictim(newcomer: 100));

    [Fact]
    public void Constructor_ASetHoldingAStamp_Throws()
    {
        var stamps = new AvlTree<long>();
        stamps.Insert(1);

        Assert.Throws<ArgumentException>(() => new RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>(stamps));
    }

    private static RankedEvictionPolicy<int, long, AvlTree<long>, LastUse> Inserted(params int[] keys) => Inserted(new AvlTree<long>(), keys);

    private static RankedEvictionPolicy<int, long, AvlTree<long>, LastUse> Inserted(AvlTree<long> stamps, params int[] keys)
    {
        var policy = new RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>(stamps);

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }
}
