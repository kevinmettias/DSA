using DSAExperimentation.Algorithms.Sifting;
using DSAExperimentation.DataStructures.Heap;

namespace DSAExperimentation.Tests.DataStructures.Heap;

// Every IPriorityQueue witness - Heap's hand-written sift, DaryHeap's walk over a complete-tree shape
// and HeapByTopology's general walk - answers the contract's laws under both orders; and witnesses
// that rank by the same order release the same sequence of priorities from the same pushes.
public sealed partial class PriorityQueueCapabilityTests
{
    private const int Ternary = 3;

    private static readonly int[] Pushes = [4, 1, 7, 1, 9, 0, 6];

    [Fact]
    public void Witnesses_RankingByTheMinimumOrder_ReleaseTheSamePriorities()
    {
        var expected = Released(new Heap<int, MinHeapOrder<int>>());

        Assert.Equal(expected, Released(new HeapByTopology<int, MinHeapOrder<int>>()));
        Assert.Equal(expected, Released(new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex>(new DaryHeapIndex(Ternary))));
    }

    [Fact]
    public void Witnesses_RankingByTheMaximumOrder_ReleaseTheSamePriorities()
    {
        var expected = Released(new Heap<int, MaxHeapOrder<int>>());

        Assert.Equal(expected, Released(new HeapByTopology<int, MaxHeapOrder<int>>()));
        Assert.Equal(expected, Released(new DaryHeap<int, MaxHeapOrder<int>, BinaryHeapIndex>(new BinaryHeapIndex())));
    }

    private static List<int> Released<TOrder>(IPriorityQueue<int, TOrder> queue)
        where TOrder : struct, IHeapOrder<int>
    {
        foreach (var value in Pushes)
        {
            queue.Push(value);
        }

        var released = new List<int>();

        while (queue.TryPop(out var item))
        {
            released.Add(item);
        }

        return released;
    }

    public sealed class HeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new Heap<int, MinHeapOrder<int>>();
    }

    public sealed class HeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new Heap<int, MaxHeapOrder<int>>();
    }

    public sealed class HeapByTopologyByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new HeapByTopology<int, MinHeapOrder<int>>();
    }

    public sealed class HeapByTopologyByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new HeapByTopology<int, MaxHeapOrder<int>>();
    }

    public sealed class TernaryDaryHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() =>
            new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex>(new DaryHeapIndex(Ternary));
    }

    public sealed class BinaryDaryHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() =>
            new DaryHeap<int, MaxHeapOrder<int>, BinaryHeapIndex>(new BinaryHeapIndex());
    }
}
