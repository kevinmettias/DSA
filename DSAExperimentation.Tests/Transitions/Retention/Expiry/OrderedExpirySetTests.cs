using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The ordered set holds one life per key: a restarted life replaces the old one rather than joining it, and a count
// takes ended lives out of the set. The law suite holds the answers.
public sealed partial class OrderedExpirySetTests
{
    private const int TimeToLive = 4;

    [Fact]
    public void Set_AKeyAlreadyAlive_ReplacesItsLifeInTheSet()
    {
        var lives = new AvlTree<(int Expiry, long Sequence)>();
        var set = new OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>(TimeToLive, lives);
        set.Set(1, now: 0);

        set.Set(1, now: 2);

        Assert.Equal(1, lives.Count);
    }

    [Fact]
    public void CountAlive_AfterEveryLifeEnded_EmptiesTheSet()
    {
        var lives = new AvlTree<(int Expiry, long Sequence)>();
        var set = new OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>(TimeToLive, lives);
        set.Set(1, now: 0);

        Assert.Equal((0, 0), (set.CountAlive(TimeToLive), lives.Count));
    }

    [Fact]
    public void TryRenew_AKeyNeverSet_IsFalse() => Assert.False(new OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>(TimeToLive, new()).TryRenew(3, 0));

    [Fact]
    public void OrderedExpirySet_ALifetimeBelowOne_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>(0, new()));

    [Fact]
    public void Constructor_ASetHoldingALife_Throws()
    {
        var lives = new AvlTree<(int Expiry, long Sequence)>();
        lives.Insert((5, 0));

        Assert.Throws<ArgumentException>(() => new OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>(4, lives));
    }
}
