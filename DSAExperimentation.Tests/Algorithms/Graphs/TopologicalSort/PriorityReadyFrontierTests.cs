using DSAExperimentation.Algorithms.Graphs.TopologicalSort;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using MinQueue = DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps.Heap<int, DSAExperimentation.DataStructures.Capabilities.PriorityQueues.MinHeapOrder<int>>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.TopologicalSort;

// The priority frontier's own members: a release is ranked, so the least ready node comes out first under a min order;
// a take answers false when none is ready; the count follows releases; and a queue that is not empty is refused.
public sealed partial class PriorityReadyFrontierTests
{
    [Fact]
    public void Release_TwoNodes_AreTakenLeastFirst()
    {
        var frontier = Create();
        frontier.Release(4);
        frontier.Release(2);
        frontier.TryTakeNext(out var first);

        Assert.Equal(2, first);
    }

    [Fact]
    public void TryTakeNext_NothingReady_IsFalse() => Assert.False(Create().TryTakeNext(out _));

    [Fact]
    public void Count_AfterTwoReleases_IsTwo()
    {
        var frontier = Create();
        frontier.Release(4);
        frontier.Release(2);

        Assert.Equal(2, frontier.Count);
    }

    [Fact]
    public void Constructor_AQueueHoldingANode_Throws()
    {
        var queue = new MinQueue();
        queue.Push(1);

        Assert.Throws<ArgumentException>(() => new PriorityReadyFrontier<int, MinHeapOrder<int>, MinQueue>(queue));
    }

    private static PriorityReadyFrontier<int, MinHeapOrder<int>, MinQueue> Create() => new(new MinQueue());
}
