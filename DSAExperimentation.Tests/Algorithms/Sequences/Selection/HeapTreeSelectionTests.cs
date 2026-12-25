using DSAExperimentation.Algorithms.Sequences.Selection;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Selection;

// The binary-heap contract's consumer (program S, R4) at its edges; the contract suite runs it over every
// heap that declares the contract. An empty heap and k = 0 read nothing; a k past the heap's size reads it
// all, best first; a heap under a maximum order reads largest first; the heap is left as it was; a negative
// k and a null heap are refused.
public sealed partial class HeapTreeSelectionTests
{
    private static readonly int[] Pushes = [5, 1, 8, 1, 9, 3, 7, 3];

    [Fact]
    public void Best_OfAnEmptyHeap_OrForZero_ReadsNothing()
    {
        var filled = new IntMinBinaryHeap();
        Fill(filled);

        var empty = HeapTreeSelection.Best<IntMinBinaryHeap, int, MinHeapOrder<int>>(new IntMinBinaryHeap(), 3);
        var none = HeapTreeSelection.Best<IntMinBinaryHeap, int, MinHeapOrder<int>>(filled, 0);

        Assert.Empty(empty);
        Assert.Empty(none);
    }

    [Fact]
    public void Best_PastTheHeapsSize_ReadsEveryElementBestFirst()
    {
        var heap = new IntMinBinaryHeap();
        Fill(heap);

        var best = HeapTreeSelection.Best<IntMinBinaryHeap, int, MinHeapOrder<int>>(heap, Pushes.Length * 2);

        Assert.Equal(Pushes.Order(), best);
    }

    [Fact]
    public void Best_UnderTheMaximumOrder_ReadsTheLargestFirst_AndLeavesTheHeapAsItWas()
    {
        var heap = new Heap<int, MaxHeapOrder<int>>();
        Fill(heap);

        var count = heap.Count;
        var three = HeapTreeSelection.Best<Heap<int, MaxHeapOrder<int>>, int, MaxHeapOrder<int>>(heap, 3);

        Assert.Equal(Pushes.OrderDescending().Take(3), three);
        Assert.Equal(count, heap.Count);
        Assert.True(heap.TryPeek(out var top));
        Assert.Equal(Pushes.Max(), top);
    }

    [Fact]
    public void Best_ANegativeK_OrANullHeap_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => HeapTreeSelection.Best<IntMinBinaryHeap, int, MinHeapOrder<int>>(new IntMinBinaryHeap(), -1));
        Assert.Throws<ArgumentNullException>(
            () => HeapTreeSelection.Best<IntMinBinaryHeap, int, MinHeapOrder<int>>(null!, 1));
    }

    private static void Fill<TOrder>(IPriorityQueue<int, TOrder> queue)
        where TOrder : struct, IHeapOrder<int>
    {
        foreach (var value in Pushes)
        {
            queue.Push(value);
        }
    }
}
