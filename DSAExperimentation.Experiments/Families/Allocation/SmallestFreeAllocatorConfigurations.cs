using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.Allocation;

// The smallest-free allocators (program S; phase 5, P5.1): the dedicated allocator, the general allocator over any
// minimum-first priority queue or any removable ordered set, and the scanned flags. Each factory takes the first number
// the allocator hands out, as the law suite constructs it; the bounded allocator, a benchmark arm only here, takes its
// capacity - the smallest-free suite cannot configure it, since it has no first number and refuses past its capacity,
// and the plain allocator family's suite is the one that runs it.
/// <summary>The smallest-free allocator family's configurations.</summary>
[Family(typeof(ISmallestFreeAllocator), LawSuite = "SmallestFreeAllocatorLawTests", Benchmark = "SmallestFreeAllocatorBenchmarks")]
public static class SmallestFreeAllocatorConfigurations
{
    /// <summary>The dedicated allocator.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SmallestFreeAllocator Dedicated(int first) => new(first);

    /// <summary>The bounded allocator.</summary>
    /// <param name="capacity">How many numbers it can hold.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("Bounded", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true,
        Reason = "SmallestFreeAllocatorLawTests configures each configuration with the first number it hands out and runs it past any "
            + "capacity; a bounded allocator has neither, so AllocatorLawTests verifies it and this family's benchmark, whose run 36 measured it, admits it",
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BoundedAllocator Bounded(int capacity) => new(capacity);

    /// <summary>The general allocator over the dedicated allocator's own binary heap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static QueueSmallestFreeAllocator<Heap<int, MinHeapOrder<int>>> QueueInHeap(int first) => new(first, new());

    /// <summary>The general allocator over the int-specialized binary heap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInIntHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static QueueSmallestFreeAllocator<IntMinBinaryHeap> QueueInIntHeap(int first) => new(first, new());

    /// <summary>The general allocator over the pairing heap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInPairingHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static QueueSmallestFreeAllocator<PairingHeap<int, MinHeapOrder<int>>> QueueInPairingHeap(int first) => new(first, new());

    /// <summary>The general allocator over the skew heap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInSkewHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static QueueSmallestFreeAllocator<SkewHeap<int, MinHeapOrder<int>>> QueueInSkewHeap(int first) => new(first, new());

    /// <summary>The general allocator over the binomial heap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInBinomialHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static QueueSmallestFreeAllocator<BinomialHeap<int, MinHeapOrder<int>>> QueueInBinomialHeap(int first) => new(first, new());

    /// <summary>The general allocator over the leftist heap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInLeftistHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static QueueSmallestFreeAllocator<LeftistHeap<int, MinHeapOrder<int>>> QueueInLeftistHeap(int first) => new(first, new());

    /// <summary>The general allocator over the AVL tree.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("OrderedInAvlTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static OrderedSmallestFreeAllocator<AvlTree<int>> OrderedInAvlTree(int first) => new(first, new());

    /// <summary>The general allocator over the treap.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <param name="priorities">The stream the treap draws its priorities from.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("OrderedInTreap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static OrderedSmallestFreeAllocator<Treap<int>> OrderedInTreap(int first, Random priorities) => new(first, new(priorities));

    /// <summary>The general allocator over the skip list.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <param name="towers">The stream the skip list draws its towers from.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("OrderedInSkipList", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static OrderedSmallestFreeAllocator<SkipList<int>> OrderedInSkipList(int first, Random towers) => new(first, new(towers));

    /// <summary>The general allocator over the sorted array.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("OrderedInSortedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static OrderedSmallestFreeAllocator<SortedArraySet<int>> OrderedInSortedArray(int first) => new(first, new());

    /// <summary>The general allocator over the unbalanced search tree.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("OrderedInSearchTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static OrderedSmallestFreeAllocator<BinarySearchTree<int>> OrderedInSearchTree(int first) => new(first, new());

    /// <summary>The scanned flags.</summary>
    /// <param name="first">The first number handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("Scan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 36", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScanSmallestFreeAllocator Scan(int first) => new(first);
}
