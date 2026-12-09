using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// Every IPriorityQueue witness - Heap's hand-written sift, DaryHeap's walk over a complete-tree shape
// and HeapByTopology's general walk - answers the contract's laws under both orders; and witnesses
// that rank by the same order release the same sequence of priorities from the same pushes. Since S2
// (program S, 2026-12-08) the suite covers every implementation the inventory found outside it: both
// linked heaps under both orders, a quaternary shape, and the segmented buffer - and the composed heap
// under two sifts and the partially specialized binary heap - and since the meld family's arms the binomial and
// randomized heaps, the array heap made meldable, and the scanned list.
public sealed partial class PriorityQueueCapabilityTests
{
    private const int Ternary = 3;
    private const int Quaternary = 4;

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

    public sealed class LeftistHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new LeftistHeap<int, MinHeapOrder<int>>();
    }

    public sealed class LeftistHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new LeftistHeap<int, MaxHeapOrder<int>>();
    }

    public sealed class SkewHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new SkewHeap<int, MinHeapOrder<int>>();
    }

    public sealed class SkewHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new SkewHeap<int, MaxHeapOrder<int>>();
    }

    public sealed class QuaternaryDaryHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() =>
            new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(Quaternary), new());
    }

    // Over chunks of four, so the model replay crosses many chunk boundaries.
    public sealed class SegmentedBufferQuaternaryDaryHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        private const int ChunkBits = 2;

        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() =>
            new DaryHeap<int, MaxHeapOrder<int>, DaryHeapIndex, SegmentedIndexedBuffer<int>>(
                new DaryHeapIndex(Quaternary), new SegmentedIndexedBuffer<int>(ChunkBits));
    }

    public sealed class ComposedHeapHoleSiftByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() =>
            new ComposedHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>, HoleSift>(new DaryHeapIndex(Ternary), new());
    }

    public sealed class ComposedHeapBottomUpSiftByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() =>
            new ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, BottomUpSift>(new BinaryHeapIndex(), new());
    }

    // The general walk as a maintenance (S2's last strategy), at a quaternary shape: the arity S1 found the
    // walk welded away from.
    public sealed class ComposedHeapWalkSiftByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() =>
            new ComposedHeap<int, MaxHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>, WalkSift>(new DaryHeapIndex(Quaternary), new());
    }

    public sealed class BinaryHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() =>
            new BinaryHeap<int, MinHeapOrder<int>, GrowableIndexedBuffer<int>>(new());
    }

    // The dedicated minimum binary heap (program S, R4): every axis eliminated, the order among them.
    public sealed class IntMinBinaryHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new IntMinBinaryHeap();
    }

    public sealed class BinomialHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new BinomialHeap<int, MinHeapOrder<int>>();
    }

    public sealed class RandomizedMeldableHeapByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new RandomizedMeldableHeap<int, MaxHeapOrder<int>>();
    }

    public sealed class QueueAsMeldableOverHeapByMinimum : PriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MinHeapOrder<int>> Create() => new QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>();
    }

    public sealed class ScanMeldQueueByMaximum : PriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IPriorityQueue<int, MaxHeapOrder<int>> Create() => new ScanMeldQueue<int, MaxHeapOrder<int>>();
    }
}
