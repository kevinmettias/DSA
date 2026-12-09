using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

// The scanned list's pop fills the released element's place with the last one, so the cases release from the middle
// of the list and from its end; a meld appends the other list and empties it. The contract suites hold the rest.
public sealed partial class ScanMeldQueueTests
{
    [Fact]
    public void TryPop_TheBestInTheMiddle_KeepsEveryOtherElement() =>
        Assert.Equal([1, 2, 4, 4, 9], Drain(Filled<MinHeapOrder<int>>([4, 9, 1, 4, 2])));

    [Fact]
    public void Push_UnderTheMaximumOrder_PopsLargestFirst() =>
        Assert.Equal([9, 8, 5, 5, 1], Drain(Filled<MaxHeapOrder<int>>([5, 1, 9, 5, 8])));

    [Fact]
    public void TryPeek_AnEmptyQueue_IsFalse() => Assert.False(new ScanMeldQueue<int, MinHeapOrder<int>>().TryPeek(out _));

    [Fact]
    public void Meld_AnotherList_HoldsBothAndEmptiesIt()
    {
        var queue = Filled<MinHeapOrder<int>>([6, 3]);
        var other = Filled<MinHeapOrder<int>>([5, 1, 7]);

        queue.Meld(other);

        Assert.Equal((5, 0), (queue.Count, other.Count));
        Assert.Equal([1, 3, 5, 6, 7], Drain(queue));
    }

    [Fact]
    public void Count_FollowsPushesAndPops()
    {
        var queue = Filled<MinHeapOrder<int>>([3, 1, 2]);
        queue.TryPop(out _);

        Assert.Equal(2, queue.Count);
    }

    private static ScanMeldQueue<int, TOrder> Filled<TOrder>(int[] values)
        where TOrder : struct, IHeapOrder<int>
    {
        var queue = new ScanMeldQueue<int, TOrder>();

        foreach (var value in values)
        {
            queue.Push(value);
        }

        return queue;
    }

    private static List<int> Drain<TOrder>(ScanMeldQueue<int, TOrder> queue)
        where TOrder : struct, IHeapOrder<int>
    {
        var released = new List<int>();

        while (queue.TryPop(out var item))
        {
            released.Add(item);
        }

        return released;
    }
}
