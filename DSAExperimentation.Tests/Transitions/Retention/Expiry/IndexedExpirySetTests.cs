using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Transitions.Retention.Expiry;
using Lives = DSAExperimentation.Relations.Orders.PriorityQueues.Indexed.OrderedSetAsIndexedQueue<
    int,
    int,
    DSAExperimentation.Relations.Orders.PriorityQueues.MinHeapOrder<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced.AvlTree<
        DSAExperimentation.Relations.Orders.PriorityQueues.Indexed.QueuedEntry<int, int, DSAExperimentation.Relations.Orders.PriorityQueues.MinHeapOrder<int>>>>;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The queue holds one life per key: a life started again moves its key rather than joining it, and a count takes the ended
// lives out of the queue. The law suite holds the answers.
public sealed partial class IndexedExpirySetTests
{
    private const int TimeToLive = 4;

    [Fact]
    public void Set_AKeyAlreadyAlive_MovesItsLifeInTheQueue()
    {
        var lives = NewLives();
        var set = new IndexedExpirySet<int, Lives>(TimeToLive, lives);
        set.Set(1, now: 0);

        set.Set(1, now: 2);

        Assert.Equal((1, 2 + TimeToLive), (lives.Count, lives.PriorityOf(1)));
    }

    [Fact]
    public void CountAlive_AfterEveryLifeEnded_EmptiesTheQueue()
    {
        var lives = NewLives();
        var set = new IndexedExpirySet<int, Lives>(TimeToLive, lives);
        set.Set(1, now: 0);

        Assert.Equal((0, 0), (set.CountAlive(TimeToLive), lives.Count));
    }

    [Fact]
    public void TryRenew_AKeyNeverSet_IsFalse() => Assert.False(new IndexedExpirySet<int, Lives>(TimeToLive, NewLives()).TryRenew(3, 0));

    [Fact]
    public void Constructor_ALifetimeBelowOne_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new IndexedExpirySet<int, Lives>(0, NewLives()));

    [Fact]
    public void Constructor_AQueueHoldingALife_Throws()
    {
        var lives = NewLives();
        lives.Push(5, 0);

        Assert.Throws<ArgumentException>(() => new IndexedExpirySet<int, Lives>(TimeToLive, lives));
    }

    private static Lives NewLives() => new(new AvlTree<QueuedEntry<int, int, MinHeapOrder<int>>>());
}
