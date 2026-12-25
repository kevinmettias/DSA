using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The priority queues (program S; phase 5, extending the declarations to the core DSA families): the array heaps,
// the general complete-tree shapes and their composed sifts, the linked heaps, the bucket queue, the partially
// specialized binary heap and the dedicated int heap, the meldable heaps as plain queues, the array heap made
// meldable and the scanned queue, each under its order and running PriorityQueueContractTests.
/// <summary>The priority queue family's configurations.</summary>
[Family(typeof(IPriorityQueue<,>), LawSuite = "PriorityQueueContractTests")]
public static class PriorityQueueConfigurations
{
    /// <summary>The array heap under the minimum order.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("HeapByMinimum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static Heap<int, MinHeapOrder<int>> HeapByMinimum() => new();

    /// <summary>The array heap under the maximum order.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("HeapByMaximum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static Heap<int, MaxHeapOrder<int>> HeapByMaximum() => new();

    /// <summary>The general top-down walk over a complete-tree heap by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("HeapByTopologyByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static HeapByTopology<int, MinHeapOrder<int>> HeapByTopologyByMinimum() => new();

    /// <summary>The general top-down walk over a complete-tree heap by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("HeapByTopologyByMaximum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static HeapByTopology<int, MaxHeapOrder<int>> HeapByTopologyByMaximum() => new();

    /// <summary>The d-ary heap with a ternary growable buffer by minimum.</summary>
    /// <param name="ternary">The d-ary shape's arity.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("TernaryDaryHeapByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>> TernaryDaryHeapByMinimum(int ternary) =>
        new(new DaryHeapIndex(ternary), new());

    /// <summary>The d-ary heap over a caller-provided fixed array by minimum.</summary>
    /// <param name="ternary">The d-ary shape's arity.</param>
    /// <param name="capacity">How many elements the fixed buffer holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("FixedBufferTernaryDaryHeapByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, FixedIndexedBuffer<int>> FixedBufferTernaryDaryHeapByMinimum(int ternary, int capacity) =>
        new(new DaryHeapIndex(ternary), new FixedIndexedBuffer<int>(new int[capacity]));

    /// <summary>The pairing heap by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("PairingHeapByMinimum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static PairingHeap<int, MinHeapOrder<int>> PairingHeapByMinimum() => new();

    /// <summary>The pairing heap by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("PairingHeapByMaximum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static PairingHeap<int, MaxHeapOrder<int>> PairingHeapByMaximum() => new();

    /// <summary>The bucket queue filed by the integer itself by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BucketQueueByMinimum", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static BucketQueue<int, MinHeapOrder<int>, IdentityBucketKey> BucketQueueByMinimum() => new();

    /// <summary>The binary d-ary heap over a growable buffer by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BinaryDaryHeapByMaximum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static DaryHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>> BinaryDaryHeapByMaximum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The leftist heap by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("LeftistHeapByMinimum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static LeftistHeap<int, MinHeapOrder<int>> LeftistHeapByMinimum() => new();

    /// <summary>The leftist heap by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("LeftistHeapByMaximum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static LeftistHeap<int, MaxHeapOrder<int>> LeftistHeapByMaximum() => new();

    /// <summary>The skew heap by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("SkewHeapByMinimum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static SkewHeap<int, MinHeapOrder<int>> SkewHeapByMinimum() => new();

    /// <summary>The skew heap by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("SkewHeapByMaximum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static SkewHeap<int, MaxHeapOrder<int>> SkewHeapByMaximum() => new();

    /// <summary>The d-ary heap with a quaternary shape by minimum.</summary>
    /// <param name="quaternary">The d-ary shape's arity.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("QuaternaryDaryHeapByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>> QuaternaryDaryHeapByMinimum(int quaternary) =>
        new(new DaryHeapIndex(quaternary), new());

    /// <summary>The d-ary heap over a segmented buffer by maximum.</summary>
    /// <param name="quaternary">The d-ary shape's arity.</param>
    /// <param name="chunkBits">The power of two each segment holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("SegmentedBufferQuaternaryDaryHeapByMaximum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static DaryHeap<int, MaxHeapOrder<int>, DaryHeapIndex, SegmentedIndexedBuffer<int>> SegmentedBufferQuaternaryDaryHeapByMaximum(
        int quaternary,
        int chunkBits) =>
        new(new DaryHeapIndex(quaternary), new SegmentedIndexedBuffer<int>(chunkBits));

    /// <summary>The composed heap under the hole sift by minimum.</summary>
    /// <param name="ternary">The complete-tree shape's arity.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("ComposedHeapHoleSiftByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>, HoleSift> ComposedHeapHoleSiftByMinimum(int ternary) =>
        new(new DaryHeapIndex(ternary), new());

    /// <summary>The composed heap under the bottom-up sift by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("ComposedHeapBottomUpSiftByMaximum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<int>, BottomUpSift> ComposedHeapBottomUpSiftByMaximum() =>
        new(new BinaryHeapIndex(), new());

    /// <summary>The composed heap under the general walk by maximum.</summary>
    /// <param name="quaternary">The complete-tree shape's arity.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("ComposedHeapWalkSiftByMaximum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedHeap<int, MaxHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>, WalkSift> ComposedHeapWalkSiftByMaximum(int quaternary) =>
        new(new DaryHeapIndex(quaternary), new());

    /// <summary>The partially specialized binary heap by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BinaryHeapByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static BinaryHeap<int, MinHeapOrder<int>, GrowableIndexedBuffer<int>> BinaryHeapByMinimum() => new(new());

    /// <summary>The dedicated minimum binary heap, every axis eliminated.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("IntMinBinaryHeapByMinimum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static IntMinBinaryHeap IntMinBinaryHeapByMinimum() => new();

    /// <summary>The binomial heap by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("BinomialHeapByMinimum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static BinomialHeap<int, MinHeapOrder<int>> BinomialHeapByMinimum() => new();

    /// <summary>The randomized meldable heap by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("RandomizedMeldableHeapByMaximum", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static RandomizedMeldableHeap<int, MaxHeapOrder<int>> RandomizedMeldableHeapByMaximum() => new();

    /// <summary>The array heap made meldable by moving elements, by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("QueueAsMeldableOverHeapByMinimum", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>> QueueAsMeldableOverHeapByMinimum() => new();

    /// <summary>The scanned meldable queue by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("ScanMeldQueueByMaximum", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ScanMeldQueue<int, MaxHeapOrder<int>> ScanMeldQueueByMaximum() => new();
}
