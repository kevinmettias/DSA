using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The stamped policy on its own: the victim is the key under the least stamp, a use restamps a key past every other,
// a removed key's stamp leaves the set, and a policy holding no stamp refuses to name a key. The contract and
// lifecycle suites hold it inside the cache.
public sealed partial class StampedLruPolicyTests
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
        Assert.Throws<InvalidOperationException>(() => new StampedLruPolicy<int, AvlTree<long>>(new AvlTree<long>()).SelectVictim(newcomer: 100));

    [Fact]
    public void Constructor_ASetHoldingAStamp_Throws()
    {
        var stamps = new AvlTree<long>();
        stamps.Insert(1);

        Assert.Throws<ArgumentException>(() => new StampedLruPolicy<int, AvlTree<long>>(stamps));
    }

    private static StampedLruPolicy<int, AvlTree<long>> Inserted(params int[] keys) => Inserted(new AvlTree<long>(), keys);

    private static StampedLruPolicy<int, AvlTree<long>> Inserted(AvlTree<long> stamps, params int[] keys)
    {
        var policy = new StampedLruPolicy<int, AvlTree<long>>(stamps);

        foreach (var key in keys)
        {
            policy.OnInsert(key);
        }

        return policy;
    }
}
