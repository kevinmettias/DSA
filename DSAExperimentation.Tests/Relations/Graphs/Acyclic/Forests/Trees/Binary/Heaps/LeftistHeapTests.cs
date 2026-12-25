using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The review's heaps row, the mergeable configuration: the priority-queue laws Heap and DaryHeap
// answer, plus the one operation only a meldable heap has.
public sealed partial class LeftistHeapTests
{
    private static readonly int[] Values = [7, 3, 9, 1, 5, 8];

    [Fact]
    public void MinOrder_PopsInAscendingOrder()
    {
        var heap = new LeftistHeap<int, MinHeapOrder<int>>();

        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.Equal([1, 3, 5, 7, 8, 9], Drain(heap));
    }

    [Fact]
    public void MaxOrder_PopsInDescendingOrder()
    {
        var heap = new LeftistHeap<int, MaxHeapOrder<int>>();

        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.Equal([9, 8, 7, 5, 3, 1], Drain(heap));
    }

    [Fact]
    public void Meld_JoinsBothHeapsAndEmptiesTheOther()
    {
        var first = new LeftistHeap<int, MinHeapOrder<int>>();
        var second = new LeftistHeap<int, MinHeapOrder<int>>();

        foreach (var value in new[] { 7, 3, 9 })
        {
            first.Push(value);
        }

        foreach (var value in new[] { 1, 5, 8 })
        {
            second.Push(value);
        }

        first.Meld(second);

        Assert.Equal(6, first.Count);
        Assert.Equal(0, second.Count);
        Assert.False(second.TryPop(out _));
        Assert.Equal([1, 3, 5, 7, 8, 9], Drain(first));
    }

    [Fact]
    public void Empty_TryFormsAnswerFalse()
    {
        var heap = new LeftistHeap<int, MinHeapOrder<int>>();

        Assert.False(heap.TryPeek(out _));
        Assert.False(heap.TryPop(out _));
        Assert.Equal(0, heap.Count);
    }

    [Fact]
    public void PriorityQueueContract_AcceptsTheLeftistHeap()
    {
        IPriorityQueue<int, MinHeapOrder<int>> heap = new LeftistHeap<int, MinHeapOrder<int>>();
        heap.Push(2);
        heap.Push(1);

        Assert.True(heap.TryPeek(out var top));
        Assert.Equal(1, top);
        Assert.Equal([1, 2], Drain(heap));
    }

    private static List<int> Drain<TOrder>(IPriorityQueue<int, TOrder> heap)
        where TOrder : struct, IHeapOrder<int>
    {
        var drained = new List<int>();
        while (heap.TryPop(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
