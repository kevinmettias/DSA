using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The review's heaps row, the second mergeable configuration: the same priority-queue laws as the
// leftist heap, with the balance coming from the unconditional child swap.
public sealed partial class SkewHeapTests
{
    private static readonly int[] Values = [7, 3, 9, 1, 5, 8];

    [Fact]
    public void MinOrder_PopsInAscendingOrder()
    {
        var heap = new SkewHeap<int, MinHeapOrder<int>>();

        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.Equal([1, 3, 5, 7, 8, 9], Drain(heap));
    }

    [Fact]
    public void MaxOrder_PopsInDescendingOrder()
    {
        var heap = new SkewHeap<int, MaxHeapOrder<int>>();

        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.Equal([9, 8, 7, 5, 3, 1], Drain(heap));
    }

    [Fact]
    public void Meld_JoinsBothHeapsAndEmptiesTheOther()
    {
        var first = new SkewHeap<int, MinHeapOrder<int>>();
        var second = new SkewHeap<int, MinHeapOrder<int>>();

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
        var heap = new SkewHeap<int, MinHeapOrder<int>>();

        Assert.False(heap.TryPeek(out _));
        Assert.False(heap.TryPop(out _));
        Assert.Equal(0, heap.Count);
    }

    [Fact]
    public void PriorityQueueContract_AcceptsTheSkewHeap()
    {
        IPriorityQueue<int, MinHeapOrder<int>> heap = new SkewHeap<int, MinHeapOrder<int>>();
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

    // Each pair of pushes adds one node to the right spine, which nothing has shortened when the last push walks all of it.
    [Fact]
    public void Push_PastASpineAsLongAsTheHeap_KeepsTheOrder()
    {
        const int Pairs = 20_000;
        const int Late = 10_000_000;
        var heap = new SkewHeap<int, MinHeapOrder<int>>();

        for (var value = Pairs; value >= 1; value--)
        {
            heap.Push(value);
            heap.Push(Late + value);
        }

        heap.Push(2 * Late);

        Assert.Equal(
            [.. Enumerable.Range(1, Pairs), .. Enumerable.Range(Late + 1, Pairs), 2 * Late],
            Drain(heap));
    }
}
