using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The priority-queue arm's own edges: a fresh allocator hands out its first number, a released number comes back before
// a fresh one, and a number never issued is refused. The law suite holds the rest.
public sealed partial class QueueSmallestFreeAllocatorTests
{
    [Fact]
    public void TryAllocate_Fresh_HandsOutTheFirstNumber() => Assert.Equal((true, 7), (Create(7).TryAllocate(out var number), number));

    [Fact]
    public void TryAllocate_AfterARelease_HandsTheReleasedNumberBack()
    {
        var allocator = Create(0);
        allocator.TryAllocate(out _);
        allocator.TryAllocate(out _);
        allocator.TryRelease(0);

        Assert.Equal((true, 0), (allocator.TryAllocate(out var number), number));
    }

    [Fact]
    public void TryRelease_ANumberNeverIssued_IsFalse() => Assert.False(Create(0).TryRelease(0));

    [Fact]
    public void Constructor_AQueueHoldingANumber_Throws()
    {
        var queue = new PairingHeap<int, MinHeapOrder<int>>();
        queue.Push(3);

        Assert.Throws<ArgumentException>(() => new QueueSmallestFreeAllocator<PairingHeap<int, MinHeapOrder<int>>>(0, queue));
    }

    private static QueueSmallestFreeAllocator<PairingHeap<int, MinHeapOrder<int>>> Create(int first) => new(first, new());
}
