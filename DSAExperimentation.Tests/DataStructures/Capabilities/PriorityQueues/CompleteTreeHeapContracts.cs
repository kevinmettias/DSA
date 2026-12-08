using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The binary-heap contract's configurations, each running CompleteTreeHeapContractTests (program S, R4):
// the fully composed heap under each of its four sifts over two storages, the heap with the maintenance
// eliminated, the heap with shape and maintenance eliminated over fixed and segmented storage, the heap
// with storage eliminated too, and the dedicated integer heap with every axis eliminated. Each declares
// ICompleteTreeHeap<int, TOrder, BinaryHeapIndex> itself; none is wrapped.
public static partial class CompleteTreeHeapContracts
{
    private const int ChunkBits = 3;

    /// <summary>The fully composed heap: swap sift, growable buffer, minimum order.</summary>
    public sealed class ComposedHeapSwapSiftGrowableByMinimum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, SwapSift>, MinHeapOrder<int>>
    {
        protected override ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, SwapSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new());
    }

    /// <summary>The fully composed heap: swap sift, fixed buffer, maximum order.</summary>
    public sealed class ComposedHeapSwapSiftFixedByMaximum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, SwapSift>, MaxHeapOrder<int>>
    {
        protected override ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, SwapSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new(new int[capacity]));
    }

    /// <summary>The fully composed heap: hole sift, growable buffer, maximum order.</summary>
    public sealed class ComposedHeapHoleSiftGrowableByMaximum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, HoleSift>, MaxHeapOrder<int>>
    {
        protected override ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, HoleSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new());
    }

    /// <summary>The fully composed heap: hole sift, segmented buffer, minimum order.</summary>
    public sealed class ComposedHeapHoleSiftSegmentedByMinimum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, HoleSift>, MinHeapOrder<int>>
    {
        protected override ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, HoleSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new(ChunkBits));
    }

    /// <summary>The fully composed heap: bottom-up sift, growable buffer, minimum order.</summary>
    public sealed class ComposedHeapBottomUpSiftGrowableByMinimum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, BottomUpSift>, MinHeapOrder<int>>
    {
        protected override ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, BottomUpSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new());
    }

    /// <summary>The fully composed heap: bottom-up sift, fixed buffer, maximum order.</summary>
    public sealed class ComposedHeapBottomUpSiftFixedByMaximum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, BottomUpSift>, MaxHeapOrder<int>>
    {
        protected override ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, BottomUpSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new(new int[capacity]));
    }

    /// <summary>The fully composed heap: the general walk, growable buffer, maximum order.</summary>
    public sealed class ComposedHeapWalkSiftGrowableByMaximum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, WalkSift>, MaxHeapOrder<int>>
    {
        protected override ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, WalkSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new());
    }

    /// <summary>The fully composed heap: the general walk, segmented buffer, minimum order.</summary>
    public sealed class ComposedHeapWalkSiftSegmentedByMinimum
        : CompleteTreeHeapContractTests<ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, WalkSift>, MinHeapOrder<int>>
    {
        protected override ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, WalkSift> Create(int capacity) =>
            new(new BinaryHeapIndex(), new(ChunkBits));
    }

    /// <summary>The heap with the maintenance eliminated, configured binary.</summary>
    public sealed class DaryHeapBinaryByMinimum
        : CompleteTreeHeapContractTests<DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>>, MinHeapOrder<int>>
    {
        protected override DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>> Create(int capacity) =>
            new(new BinaryHeapIndex(), new());
    }

    /// <summary>The heap with shape and maintenance eliminated, over a fixed buffer.</summary>
    public sealed class BinaryHeapFixedByMaximum
        : CompleteTreeHeapContractTests<BinaryHeap<int, MaxHeapOrder<int>, FixedIndexedBuffer<int>>, MaxHeapOrder<int>>
    {
        protected override BinaryHeap<int, MaxHeapOrder<int>, FixedIndexedBuffer<int>> Create(int capacity) =>
            new(new(new int[capacity]));
    }

    /// <summary>The heap with shape and maintenance eliminated, over a segmented buffer.</summary>
    public sealed class BinaryHeapSegmentedByMinimum
        : CompleteTreeHeapContractTests<BinaryHeap<int, MinHeapOrder<int>, SegmentedIndexedBuffer<int>>, MinHeapOrder<int>>
    {
        protected override BinaryHeap<int, MinHeapOrder<int>, SegmentedIndexedBuffer<int>> Create(int capacity) =>
            new(new(ChunkBits));
    }

    /// <summary>The heap with shape, maintenance and storage eliminated, under the minimum order.</summary>
    public sealed class HeapByMinimum : CompleteTreeHeapContractTests<Heap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override Heap<int, MinHeapOrder<int>> Create(int capacity) => new();
    }

    /// <summary>The heap with shape, maintenance and storage eliminated, under the maximum order.</summary>
    public sealed class HeapByMaximum : CompleteTreeHeapContractTests<Heap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override Heap<int, MaxHeapOrder<int>> Create(int capacity) => new();
    }

    /// <summary>The dedicated integer heap, every axis eliminated.</summary>
    public sealed class IntMinBinaryHeapDedicated : CompleteTreeHeapContractTests<IntMinBinaryHeap, MinHeapOrder<int>>
    {
        protected override IntMinBinaryHeap Create(int capacity) => new();
    }
}
