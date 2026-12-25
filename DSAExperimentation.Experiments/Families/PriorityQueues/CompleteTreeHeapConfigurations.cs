using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The core complete-tree heaps (program S, R4; phase 5): the fully composed heap under each of its four sifts over
// growable, fixed and segmented storages, the heap with the maintenance eliminated, the heap with shape and maintenance
// eliminated over fixed and segmented storage, the heap with storage eliminated too, and the dedicated integer heap with
// every axis eliminated. Each states ICompleteTreeHeap<int, TOrder, BinaryHeapIndex> and runs
// CompleteTreeHeapContractTests<THeap, TOrder>, its order type passed as the law suite's second argument.
/// <summary>The core complete-tree heap family's configurations.</summary>
[Family(typeof(ICompleteTreeHeap<,,>), LawSuite = "CompleteTreeHeapContractTests")]
public static class CompleteTreeHeapConfigurations
{
    /// <summary>The fully composed heap: swap sift, growable buffer, minimum order.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapSwapSiftGrowableByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, SwapSift>
        ComposedHeapSwapSiftGrowableByMinimum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The fully composed heap: swap sift, fixed buffer, maximum order.</summary>
    /// <param name="capacity">How many elements the fixed buffer holds.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapSwapSiftFixedByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, SwapSift>
        ComposedHeapSwapSiftFixedByMaximum(int capacity) =>
        new(new BinaryHeapIndex(), new(new int[capacity]));

    /// <summary>The fully composed heap: hole sift, growable buffer, maximum order.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapHoleSiftGrowableByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, HoleSift>
        ComposedHeapHoleSiftGrowableByMaximum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The fully composed heap: hole sift, segmented buffer, minimum order.</summary>
    /// <param name="chunkBits">The base-two logarithm of the segment size.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapHoleSiftSegmentedByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, HoleSift>
        ComposedHeapHoleSiftSegmentedByMinimum(int chunkBits) =>
        new(new BinaryHeapIndex(), new(chunkBits));

    /// <summary>The fully composed heap: bottom-up sift, growable buffer, minimum order.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapBottomUpSiftGrowableByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, BottomUpSift>
        ComposedHeapBottomUpSiftGrowableByMinimum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The fully composed heap: bottom-up sift, fixed buffer, maximum order.</summary>
    /// <param name="capacity">How many elements the fixed buffer holds.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapBottomUpSiftFixedByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>, BottomUpSift>
        ComposedHeapBottomUpSiftFixedByMaximum(int capacity) =>
        new(new BinaryHeapIndex(), new(new int[capacity]));

    /// <summary>The fully composed heap: the general walk, growable buffer, maximum order.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapWalkSiftGrowableByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, WalkSift>
        ComposedHeapWalkSiftGrowableByMaximum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The fully composed heap: the general walk, segmented buffer, minimum order.</summary>
    /// <param name="chunkBits">The base-two logarithm of the segment size.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "ComposedHeapWalkSiftSegmentedByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, WalkSift>
        ComposedHeapWalkSiftSegmentedByMinimum(int chunkBits) =>
        new(new BinaryHeapIndex(), new(chunkBits));

    /// <summary>The heap with the maintenance eliminated, configured binary.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "DaryHeapBinaryByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>>
        DaryHeapBinaryByMinimum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The heap with shape and maintenance eliminated, over a fixed buffer.</summary>
    /// <param name="capacity">How many elements the fixed buffer holds.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "BinaryHeapFixedByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static BinaryHeap<int, MaxHeapOrder<int>, FixedIndexedBuffer<int>>
        BinaryHeapFixedByMaximum(int capacity) =>
        new(new(new int[capacity]));

    /// <summary>The heap with shape and maintenance eliminated, over a segmented buffer.</summary>
    /// <param name="chunkBits">The base-two logarithm of the segment size.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "BinaryHeapSegmentedByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static BinaryHeap<int, MinHeapOrder<int>, SegmentedIndexedBuffer<int>>
        BinaryHeapSegmentedByMinimum(int chunkBits) =>
        new(new(chunkBits));

    /// <summary>The heap with shape, maintenance and storage eliminated, under the minimum order.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "HeapByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static Heap<int, MinHeapOrder<int>> HeapByMinimum() => new();

    /// <summary>The heap with shape, maintenance and storage eliminated, under the maximum order.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "HeapByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static Heap<int, MaxHeapOrder<int>> HeapByMaximum() => new();

    /// <summary>The dedicated integer heap, every axis eliminated.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "IntMinBinaryHeapDedicated",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static IntMinBinaryHeap IntMinBinaryHeapDedicated() => new();
}
