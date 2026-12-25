using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using BinaryMinHeap = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.DaryHeap<int, DSAExperimentation.Relations.Orders.PriorityQueues.MinHeapOrder<int>, DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.BinaryHeapIndex, DSAExperimentation.DataStructures.Sequences.Arrays.GrowableIndexedBuffer<int>>;
using QuaternaryMaxHeap = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.DaryHeap<int, DSAExperimentation.Relations.Orders.PriorityQueues.MaxHeapOrder<int>, DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.DaryHeapIndex, DSAExperimentation.DataStructures.Sequences.Arrays.GrowableIndexedBuffer<int>>;
using TernaryMinHeap = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.DaryHeap<int, DSAExperimentation.Relations.Orders.PriorityQueues.MinHeapOrder<int>, DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.DaryHeapIndex, DSAExperimentation.DataStructures.Sequences.Arrays.GrowableIndexedBuffer<int>>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The review's heap family: one maintenance walk over any complete-tree shape, the binary heap being
// the d = 2 configuration. These tests hold the d-ary configurations to the priority-queue laws Heap
// answers and check that the binary configuration agrees with Heap element for element.
public sealed partial class DaryHeapTests
{
    private static readonly int[] Values = [7, 3, 9, 1, 5, 8];

    [Fact]
    public void BinaryShape_PopsInAscendingOrder_AgreeingWithTheBinaryHeap()
    {
        var dary = new BinaryMinHeap(new BinaryHeapIndex(), new());
        var binary = new Heap<int, MinHeapOrder<int>>();
        foreach (var value in Values)
        {
            dary.Push(value);
            binary.Push(value);
        }

        var daryOrder = Drain(dary);
        var binaryOrder = Drain(binary);

        Assert.Equal(binaryOrder, daryOrder);
        Assert.Equal([1, 3, 5, 7, 8, 9], daryOrder);
    }

    [Fact]
    public void TernaryShape_PopsInAscendingOrder()
    {
        var heap = new TernaryMinHeap(new DaryHeapIndex(3), new());
        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.Equal([1, 3, 5, 7, 8, 9], Drain(heap));
    }

    [Fact]
    public void QuaternaryShape_MaxOrder_PopsInDescendingOrder()
    {
        var heap = new QuaternaryMaxHeap(new DaryHeapIndex(4), new());
        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.Equal([9, 8, 7, 5, 3, 1], Drain(heap));
    }

    [Fact]
    public void Empty_TryFormsAnswerFalseAndChangeNothing()
    {
        var heap = new TernaryMinHeap(new DaryHeapIndex(3), new());

        Assert.False(heap.TryPeek(out _));
        Assert.False(heap.TryPop(out _));
        Assert.Equal(0, heap.Count);
    }

    [Fact]
    public void Shape_ArityBelowTwo_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => _ = new DaryHeapIndex(1));

    [Fact]
    public void PriorityQueueContract_AcceptsTheBinaryHeapAndTheDaryHeap()
    {
        IPriorityQueue<int, MinHeapOrder<int>>[] queues =
        [
            new Heap<int, MinHeapOrder<int>>(),
            new BinaryMinHeap(new BinaryHeapIndex(), new()),
        ];

        foreach (var queue in queues)
        {
            queue.Push(2);
            queue.Push(1);

            Assert.True(queue.TryPeek(out var top));
            Assert.Equal(1, top);
            Assert.Equal([1, 2], Drain(queue));
        }
    }

    private static List<int> Drain<TOrder>(IPriorityQueue<int, TOrder> queue)
        where TOrder : struct, IHeapOrder<int>
    {
        var drained = new List<int>();
        while (queue.TryPop(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
