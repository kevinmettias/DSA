using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The decrease-key (indexed) priority queues (program S; phase 5, extending the declarations to the core DSA families):
// the dedicated dense-key binary heap under both orders, the general tree heap over binary and 4-ary shapes, the scanned
// queue under both orders, and the keyed heap over hashed and over stamped dense maps. Each states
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

    /// <summary>The general tree heap over the binary shape, minimum-first.</summary>
    /// <param name="keys">How many distinct keys the heap can hold.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "TreeHeapOverBinaryShapeContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static IndexedTreeHeap<int, MinHeapOrder<int>, BinaryHeapIndex> TreeHeapOverBinaryShapeContract(int keys) =>
        new(keys, default);

    /// <summary>The general tree heap over a 4-ary shape, maximum-first.</summary>
    /// <param name="keys">How many distinct keys the heap can hold.</param>
    /// <param name="arity">The tree's branching factor.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "TreeHeapOverFourAryShapeContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static IndexedTreeHeap<int, MaxHeapOrder<int>, DaryHeapIndex> TreeHeapOverFourAryShapeContract(int keys, int arity) =>
        new(keys, new(arity));

    /// <summary>The scanned queue, minimum-first.</summary>
    /// <param name="keys">How many distinct keys the queue can hold.</param>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ScanIndexedQueueByMinimumContract",
        Rung.ProblemMinimal,
        ConfigurationRole.ProblemMinimal,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ScanIndexedQueue<int, MinHeapOrder<int>> ScanIndexedQueueByMinimumContract(int keys) => new(keys);

    /// <summary>The scanned queue, maximum-first.</summary>
    /// <param name="keys">How many distinct keys the queue can hold.</param>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ScanIndexedQueueByMaximumContract",
        Rung.ProblemMinimal,
        ConfigurationRole.ProblemMinimal,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ScanIndexedQueue<int, MaxHeapOrder<int>> ScanIndexedQueueByMaximumContract(int keys) => new(keys);

    /// <summary>The keyed heap over hashed property maps, minimum-first.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "KeyedIndexedHeapOverHashedMapsContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static KeyedIndexedHeap<int, int, MinHeapOrder<int>, GrowableIndexedBuffer<int>, HashVertexMap<int, int>, HashVertexMap<int, int>>
        KeyedIndexedHeapOverHashedMapsContract() =>
        new(new(), new(), new());

    /// <summary>The keyed heap over stamped dense maps, maximum-first.</summary>
    /// <param name="keys">How many keys the dense universe holds.</param>
    /// <param name="chunkBits">The base-two logarithm of the key buffer's segment size.</param>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "KeyedIndexedHeapOverStampedMapsContract",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static KeyedIndexedHeap<int, int, MaxHeapOrder<int>, SegmentedIndexedBuffer<int>,
        StampedDenseVertexMap<int, int, DenseRangeVertices>, StampedDenseVertexMap<int, int, DenseRangeVertices>>
        KeyedIndexedHeapOverStampedMapsContract(int keys, int chunkBits)
    {
        var universe = new DenseRangeVertices(keys);

        return new(new SegmentedIndexedBuffer<int>(chunkBits), new(universe), new(universe));
    }
}
