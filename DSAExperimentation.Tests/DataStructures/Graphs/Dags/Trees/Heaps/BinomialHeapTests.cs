using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

// The binomial heap's forest is the count's binary digits, so its cases are counts whose digits carry: seven elements
// are trees of orders 0, 1 and 2, and melding three with five carries into one tree of order 3. The contract suites
// hold the rest.
public sealed partial class BinomialHeapTests
{
    [Fact]
    public void Push_SevenElements_PopsThemInAscendingOrder() =>
        Assert.Equal([1, 2, 3, 4, 5, 6, 7], Drain(Filled<MinHeapOrder<int>>([4, 7, 1, 6, 2, 5, 3])));

    [Fact]
    public void TryPop_UnderTheMaximumOrder_ReleasesLargestFirst() =>
        Assert.Equal([9, 8, 5, 5, 1], Drain(Filled<MaxHeapOrder<int>>([5, 1, 9, 5, 8])));

    [Fact]
    public void OrdersHeld_SevenElements_AreZeroOneAndTwo() => Assert.Equal([0, 1, 2], Filled<MinHeapOrder<int>>([4, 7, 1, 6, 2, 5, 3]).OrdersHeld());

    [Fact]
    public void OrdersHeld_ThreeMeldedIntoFive_IsOneTreeOfOrderThree()
    {
        var heap = Filled<MinHeapOrder<int>>([10, 30, 50, 70, 90]);

        heap.Meld(Filled<MinHeapOrder<int>>([20, 40, 60]));

        Assert.Equal([3], heap.OrdersHeld());
    }

    [Fact]
    public void TryPeek_AnEmptyHeap_IsFalse() => Assert.False(new BinomialHeap<int, MinHeapOrder<int>>().TryPeek(out _));

    [Fact]
    public void Meld_ThreeIntoFive_CarriesIntoOneOrderedUnion()
    {
        var heap = Filled<MinHeapOrder<int>>([10, 30, 50, 70, 90]);
        var other = Filled<MinHeapOrder<int>>([20, 40, 60]);

        heap.Meld(other);

        Assert.Equal([10, 20, 30, 40, 50, 60, 70, 90], Drain(heap));
    }

    [Fact]
    public void Count_FollowsPushesAndPops()
    {
        var heap = Filled<MinHeapOrder<int>>([3, 1, 2]);
        heap.TryPop(out _);

        Assert.Equal(2, heap.Count);
    }

    private static BinomialHeap<int, TOrder> Filled<TOrder>(int[] values)
        where TOrder : struct, IHeapOrder<int>
    {
        var heap = new BinomialHeap<int, TOrder>();

        foreach (var value in values)
        {
            heap.Push(value);
        }

        return heap;
    }

    private static List<int> Drain<TOrder>(BinomialHeap<int, TOrder> heap)
        where TOrder : struct, IHeapOrder<int>
    {
        var released = new List<int>();

        while (heap.TryPop(out var item))
        {
            released.Add(item);
        }

        return released;
    }
}
