using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// Meld's configurations, each running MeldablePriorityQueueContractTests under both orders: the three linked heaps
// it was written for, and since the meld family's arms (program S) the binomial and randomized heaps, the array heap
// made meldable by moving elements, the pairing heap made meldable the same way (the review of 2026-12-09), and the
// scanned list.
public static partial class MeldablePriorityQueueContracts
{
    /// <summary>The pairing heap, linking two roots, by minimum.</summary>
    public sealed class PairingHeapMeldByMinimum : MeldablePriorityQueueContractTests<PairingHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override PairingHeap<int, MinHeapOrder<int>> Create() => new();
    }

    /// <summary>The pairing heap, linking two roots, by maximum.</summary>
    public sealed class PairingHeapMeldByMaximum : MeldablePriorityQueueContractTests<PairingHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override PairingHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    /// <summary>The leftist heap, merging right spines by rank, by minimum.</summary>
    public sealed class LeftistHeapMeldByMinimum : MeldablePriorityQueueContractTests<LeftistHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override LeftistHeap<int, MinHeapOrder<int>> Create() => new();
    }

    /// <summary>The leftist heap, merging right spines by rank, by maximum.</summary>
    public sealed class LeftistHeapMeldByMaximum : MeldablePriorityQueueContractTests<LeftistHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override LeftistHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    /// <summary>The skew heap, merging right spines with a swap, by minimum.</summary>
    public sealed class SkewHeapMeldByMinimum : MeldablePriorityQueueContractTests<SkewHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override SkewHeap<int, MinHeapOrder<int>> Create() => new();
    }

    /// <summary>The skew heap, merging right spines with a swap, by maximum.</summary>
    public sealed class SkewHeapMeldByMaximum : MeldablePriorityQueueContractTests<SkewHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override SkewHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    /// <summary>The binomial heap, melding by binary addition, by minimum.</summary>
    public sealed class BinomialHeapMeldByMinimum : MeldablePriorityQueueContractTests<BinomialHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override BinomialHeap<int, MinHeapOrder<int>> Create() => new();
    }

    /// <summary>The binomial heap, melding by binary addition, by maximum.</summary>
    public sealed class BinomialHeapMeldByMaximum : MeldablePriorityQueueContractTests<BinomialHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override BinomialHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    /// <summary>The randomized heap, merging into a child the coin picks, by minimum.</summary>
    public sealed class RandomizedHeapMeldByMinimum : MeldablePriorityQueueContractTests<RandomizedMeldableHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override RandomizedMeldableHeap<int, MinHeapOrder<int>> Create() => new();
    }

    /// <summary>The randomized heap, merging into a child the coin picks, by maximum.</summary>
    public sealed class RandomizedHeapMeldByMaximum : MeldablePriorityQueueContractTests<RandomizedMeldableHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override RandomizedMeldableHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    /// <summary>The array heap made meldable by moving the smaller queue's elements, by minimum.</summary>
    public sealed class ArrayHeapMovingElementsMeldByMinimum : MeldablePriorityQueueContractTests<QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>, MinHeapOrder<int>>
    {
        protected override QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>> Create() => new();
    }

    /// <summary>The pairing heap made meldable by moving the smaller queue's elements, by minimum.</summary>
    public sealed class PairingHeapMovingElementsMeldByMinimum
        : MeldablePriorityQueueContractTests<QueueAsMeldable<int, MinHeapOrder<int>, PairingHeap<int, MinHeapOrder<int>>>, MinHeapOrder<int>>
    {
        protected override QueueAsMeldable<int, MinHeapOrder<int>, PairingHeap<int, MinHeapOrder<int>>> Create() => new();
    }

    /// <summary>The pairing heap made meldable by moving the smaller queue's elements, by maximum.</summary>
    public sealed class PairingHeapMovingElementsMeldByMaximum
        : MeldablePriorityQueueContractTests<QueueAsMeldable<int, MaxHeapOrder<int>, PairingHeap<int, MaxHeapOrder<int>>>, MaxHeapOrder<int>>
    {
        protected override QueueAsMeldable<int, MaxHeapOrder<int>, PairingHeap<int, MaxHeapOrder<int>>> Create() => new();
    }

    /// <summary>The array heap made meldable by moving the smaller queue's elements, by maximum.</summary>
    public sealed class ArrayHeapMovingElementsMeldByMaximum : MeldablePriorityQueueContractTests<QueueAsMeldable<int, MaxHeapOrder<int>, Heap<int, MaxHeapOrder<int>>>, MaxHeapOrder<int>>
    {
        protected override QueueAsMeldable<int, MaxHeapOrder<int>, Heap<int, MaxHeapOrder<int>>> Create() => new();
    }

    /// <summary>The unordered list, appending on meld, by minimum.</summary>
    public sealed class ScannedListMeldByMinimum : MeldablePriorityQueueContractTests<ScanMeldQueue<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override ScanMeldQueue<int, MinHeapOrder<int>> Create() => new();
    }

    /// <summary>The unordered list, appending on meld, by maximum.</summary>
    public sealed class ScannedListMeldByMaximum : MeldablePriorityQueueContractTests<ScanMeldQueue<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override ScanMeldQueue<int, MaxHeapOrder<int>> Create() => new();
    }
}
