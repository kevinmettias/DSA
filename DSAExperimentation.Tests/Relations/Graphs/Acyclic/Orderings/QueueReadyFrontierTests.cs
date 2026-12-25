using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Orderings;

// The FIFO frontier's own members: a release joins behind the ready nodes, a take answers false when none is ready, the
// count follows releases, and a queue that is not empty is refused. ReadyFrontierArmsTests sorts a graph through it.
public sealed partial class QueueReadyFrontierTests
{
    [Fact]
    public void Release_TwoNodes_AreTakenInTheOrderTheyBecameReady()
    {
        var frontier = new QueueReadyFrontier<int, DsaQueue>(new());
        frontier.Release(4);
        frontier.Release(2);
        frontier.TryTakeNext(out var first);

        Assert.Equal(4, first);
    }

    [Fact]
    public void TryTakeNext_NothingReady_IsFalse() => Assert.False(new QueueReadyFrontier<int, DsaQueue>(new()).TryTakeNext(out _));

    [Fact]
    public void Count_AfterTwoReleases_IsTwo()
    {
        var frontier = new QueueReadyFrontier<int, DsaQueue>(new());
        frontier.Release(4);
        frontier.Release(2);

        Assert.Equal(2, frontier.Count);
    }

    [Fact]
    public void Constructor_AQueueHoldingANode_Throws()
    {
        var queue = new DsaQueue();
        queue.Enqueue(1);

        Assert.Throws<ArgumentException>(() => new QueueReadyFrontier<int, DsaQueue>(queue));
    }
}
