using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Products.Sequences.Linked;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The decrease-key (indexed) priority queues (program S; phase 5, extending the declarations to the core DSA families):
// the dedicated dense-key binary heap under both orders, the composed indexed heap over binary and 4-ary shapes, over
// hashed and stamped positions and with each sift, the scanned queue under both orders, and two ordered sets read as queues. Each states
// IIndexedPriorityQueue<int, int, TOrder> and runs IndexedPriorityQueueContractTests<TQueue, TOrder>, its order type
// passed as the law suite's second argument.
/// <summary>The indexed priority queue family's configurations.</summary>
[Family(typeof(IIndexedPriorityQueue<,,>), LawSuite = "IndexedPriorityQueueContractTests")]
public static class IndexedPriorityQueueConfigurations
{
    /// <summary>The dedicated dense-key binary heap, minimum-first.</summary>
    /// <param name="keys">How many distinct keys the heap can hold.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "IndexedHeapByMinimumContract",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static IndexedHeap<int, MinHeapOrder<int>> IndexedHeapByMinimumContract(int keys) => new(keys);

    /// <summary>The dedicated dense-key binary heap, maximum-first.</summary>
    /// <param name="keys">How many distinct keys the heap can hold.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "IndexedHeapByMaximumContract",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static IndexedHeap<int, MaxHeapOrder<int>> IndexedHeapByMaximumContract(int keys) => new(keys);

    /// <summary>The composed indexed heap over the binary shape, minimum-first.</summary>
    /// <param name="keys">How many distinct keys the heap can hold.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "TreeHeapOverBinaryShapeContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedIndexedHeap<int, int, MinHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<(int Key, int Priority)>, DenseVertexMap<int, int, DenseRangeVertices>, SwapSift>
        TreeHeapOverBinaryShapeContract(int keys) =>
        new(default, new(new (int, int)[keys]), new(new(keys)));

    /// <summary>The composed indexed heap over a 4-ary shape, maximum-first.</summary>
    /// <param name="keys">How many distinct keys the heap can hold.</param>
    /// <param name="arity">The tree's branching factor.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "TreeHeapOverFourAryShapeContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedIndexedHeap<int, int, MaxHeapOrder<int>, DaryHeapIndex, FixedIndexedBuffer<(int Key, int Priority)>, DenseVertexMap<int, int, DenseRangeVertices>, SwapSift>
        TreeHeapOverFourAryShapeContract(int keys, int arity) =>
        new(new(arity), new(new (int, int)[keys]), new(new(keys)));

    /// <summary>The scanned queue, minimum-first.</summary>
    /// <param name="keys">How many distinct keys the queue can hold.</param>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ScanIndexedQueueByMinimumContract",
        Rung.ProblemMinimal,
        ConfigurationRole.ProblemMinimal,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ScanIndexedQueue<int, int, MinHeapOrder<int>, FixedIndexedBuffer<(int Key, int Priority)>, DenseVertexMap<int, int, DenseRangeVertices>>
        ScanIndexedQueueByMinimumContract(int keys) =>
        new(new(new (int, int)[keys]), new(new(keys)));

    /// <summary>The scanned queue, maximum-first.</summary>
    /// <param name="keys">How many distinct keys the queue can hold.</param>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ScanIndexedQueueByMaximumContract",
        Rung.ProblemMinimal,
        ConfigurationRole.ProblemMinimal,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ScanIndexedQueue<int, int, MaxHeapOrder<int>, FixedIndexedBuffer<(int Key, int Priority)>, DenseVertexMap<int, int, DenseRangeVertices>>
        ScanIndexedQueueByMaximumContract(int keys) =>
        new(new(new (int, int)[keys]), new(new(keys)));

    /// <summary>The composed indexed heap over hashed positions and the hole sift, minimum-first.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "IndexedHeapOverHashedPositionsContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ComposedIndexedHeap<int, int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<(int Key, int Priority)>, HashVertexMap<int, int>, HoleSift>
        IndexedHeapOverHashedPositionsContract() =>
        new(default, new(), new());

    /// <summary>The composed indexed heap over stamped positions and the bottom-up sift, maximum-first.</summary>
    /// <param name="keys">How many keys the dense universe holds.</param>
    /// <param name="chunkBits">The base-two logarithm of the entry buffer's segment size.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "IndexedHeapOverStampedPositionsContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ComposedIndexedHeap<int, int, MaxHeapOrder<int>, BinaryHeapIndex, SegmentedIndexedBuffer<(int Key, int Priority)>, StampedDenseVertexMap<int, int, DenseRangeVertices>, BottomUpSift>
        IndexedHeapOverStampedPositionsContract(int keys, int chunkBits) =>
        new(default, new(chunkBits), new(new(keys)));

    /// <summary>The AVL tree read as an indexed priority queue, minimum-first.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "EntriesInAvlTreeContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static OrderedSetAsIndexedQueue<int, int, MinHeapOrder<int>, AvlTree<QueuedEntry<int, int, MinHeapOrder<int>>>>
        EntriesInAvlTreeContract() => new(new());

    /// <summary>The skip list read as an indexed priority queue, maximum-first.</summary>
    /// <param name="towers">The stream the skip list draws its towers from.</param>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "EntriesInSkipListContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static OrderedSetAsIndexedQueue<int, int, MaxHeapOrder<int>, SkipList<QueuedEntry<int, int, MaxHeapOrder<int>>>>
        EntriesInSkipListContract(Random towers) => new(new(towers));
}
