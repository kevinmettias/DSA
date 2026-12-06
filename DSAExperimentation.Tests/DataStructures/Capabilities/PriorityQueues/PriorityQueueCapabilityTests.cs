using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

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
        Assert.Equal(expected, Released(new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(Ternary), new())));
    }

    [Fact]
    public void Witnesses_RankingByTheMaximumOrder_ReleaseTheSamePriorities()
    {
        var expected = Released(new Heap<int, MaxHeapOrder<int>>());

        Assert.Equal(expected, Released(new HeapByTopology<int, MaxHeapOrder<int>>()));
        Assert.Equal(expected, Released(new DaryHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>>(new BinaryHeapIndex(), new())));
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
            new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(Ternary), new());
    }

    // Over a caller-provided array: the buffer is the only difference, so the same laws hold, and the
    // model replay's 400 operations never hold more elements than the array's length.
    public sealed class FixedBufferTernaryDaryHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        private const int Capacity = 400;

        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() =>
            new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, FixedIndexedBuffer<int>>(
                new DaryHeapIndex(Ternary), new FixedIndexedBuffer<int>(new int[Capacity]));
    }

    public sealed class PairingHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new PairingHeap<int, MinHeapOrder<int>>();
    }

    public sealed class PairingHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new PairingHeap<int, MaxHeapOrder<int>>();
    }

    // Filed by the integer itself, which agrees with the minimum-first order; every value the suite
    // pushes is non-negative, as a bucket key must be.
    public sealed class BucketQueueByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() =>
            new BucketQueue<int, MinHeapOrder<int>, IdentityBucketKey>();
    }

    public sealed class BinaryDaryHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() =>
            new DaryHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>>(new BinaryHeapIndex(), new());
    }
}
