using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The core meldable priority queues (program S; phase 5): the dedicated heaps that meld by linking roots or merging
// spines and ranks - pairing, leftist, skew, binomial and randomized - each under both orders; the array heap and the
// pairing heap made meldable by moving the smaller queue's elements; and the unordered list that appends on meld.
// Each states IMeldablePriorityQueue<int, TOrder, TQueue> and runs MeldablePriorityQueueContractTests<TQueue, TOrder>,
// its order type passed as the law suite's second argument.
/// <summary>The core meldable priority queue family's configurations.</summary>
[Family(typeof(IMeldablePriorityQueue<,,>), LawSuite = "MeldablePriorityQueueContractTests")]
public static class MeldablePriorityQueueConfigurations
{
    /// <summary>The pairing heap, linking two roots, by minimum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "PairingHeapMeldByMinimum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static PairingHeap<int, MinHeapOrder<int>> PairingHeapMeldByMinimum() => new();

    /// <summary>The pairing heap, linking two roots, by maximum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "PairingHeapMeldByMaximum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static PairingHeap<int, MaxHeapOrder<int>> PairingHeapMeldByMaximum() => new();

    /// <summary>The leftist heap, merging right spines by rank, by minimum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "LeftistHeapMeldByMinimum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static LeftistHeap<int, MinHeapOrder<int>> LeftistHeapMeldByMinimum() => new();

    /// <summary>The leftist heap, merging right spines by rank, by maximum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "LeftistHeapMeldByMaximum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static LeftistHeap<int, MaxHeapOrder<int>> LeftistHeapMeldByMaximum() => new();

    /// <summary>The skew heap, merging right spines with a swap, by minimum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "SkewHeapMeldByMinimum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static SkewHeap<int, MinHeapOrder<int>> SkewHeapMeldByMinimum() => new();

    /// <summary>The skew heap, merging right spines with a swap, by maximum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "SkewHeapMeldByMaximum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static SkewHeap<int, MaxHeapOrder<int>> SkewHeapMeldByMaximum() => new();

    /// <summary>The binomial heap, melding by binary addition, by minimum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "BinomialHeapMeldByMinimum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static BinomialHeap<int, MinHeapOrder<int>> BinomialHeapMeldByMinimum() => new();

    /// <summary>The binomial heap, melding by binary addition, by maximum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "BinomialHeapMeldByMaximum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static BinomialHeap<int, MaxHeapOrder<int>> BinomialHeapMeldByMaximum() => new();

    /// <summary>The randomized heap, merging into a child the coin picks, by minimum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "RandomizedHeapMeldByMinimum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static RandomizedMeldableHeap<int, MinHeapOrder<int>> RandomizedHeapMeldByMinimum() => new();

    /// <summary>The randomized heap, merging into a child the coin picks, by maximum.</summary>
    /// <returns>An empty heap.</returns>
    [Configuration(
        "RandomizedHeapMeldByMaximum",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static RandomizedMeldableHeap<int, MaxHeapOrder<int>> RandomizedHeapMeldByMaximum() => new();

    /// <summary>The array heap made meldable by moving the smaller queue's elements, by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ArrayHeapMovingElementsMeldByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>> ArrayHeapMovingElementsMeldByMinimum() => new();

    /// <summary>The pairing heap made meldable by moving the smaller queue's elements, by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "PairingHeapMovingElementsMeldByMinimum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static QueueAsMeldable<int, MinHeapOrder<int>, PairingHeap<int, MinHeapOrder<int>>> PairingHeapMovingElementsMeldByMinimum() => new();

    /// <summary>The pairing heap made meldable by moving the smaller queue's elements, by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "PairingHeapMovingElementsMeldByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static QueueAsMeldable<int, MaxHeapOrder<int>, PairingHeap<int, MaxHeapOrder<int>>> PairingHeapMovingElementsMeldByMaximum() => new();

    /// <summary>The array heap made meldable by moving the smaller queue's elements, by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ArrayHeapMovingElementsMeldByMaximum",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static QueueAsMeldable<int, MaxHeapOrder<int>, Heap<int, MaxHeapOrder<int>>> ArrayHeapMovingElementsMeldByMaximum() => new();

    /// <summary>The unordered list, appending on meld, by minimum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ScannedListMeldByMinimum",
        Rung.ProblemMinimal,
        ConfigurationRole.ProblemMinimal,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MinHeapOrder<int>) })]
    public static ScanMeldQueue<int, MinHeapOrder<int>> ScannedListMeldByMinimum() => new();

    /// <summary>The unordered list, appending on meld, by maximum.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration(
        "ScannedListMeldByMaximum",
        Rung.ProblemMinimal,
        ConfigurationRole.ProblemMinimal,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(MaxHeapOrder<int>) })]
    public static ScanMeldQueue<int, MaxHeapOrder<int>> ScannedListMeldByMaximum() => new();
}
