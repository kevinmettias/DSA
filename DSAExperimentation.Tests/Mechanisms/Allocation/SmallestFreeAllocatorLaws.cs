using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The smallest-free configurations, each running SmallestFreeAllocatorLawTests (program S): the dedicated allocator over
// the library's binary heap; the general arm over that same heap and five other priority queues; the general arm over
// five ordered sets; and the scanned flags.
public static partial class SmallestFreeAllocatorLaws
{
    private const int TreapSeed = 41;
    private const int SkipListSeed = 43;

    /// <summary>The dedicated allocator, its released numbers in the library's binary heap.</summary>
    public sealed class Dedicated : SmallestFreeAllocatorLawTests<SmallestFreeAllocator>
    {
        protected override SmallestFreeAllocator Create(int first) => new(first);
    }

    /// <summary>The general arm over the library's binary heap, the dedicated allocator's own component.</summary>
    public sealed class QueueInHeap : SmallestFreeAllocatorLawTests<QueueSmallestFreeAllocator<Heap<int, MinHeapOrder<int>>>>
    {
        protected override QueueSmallestFreeAllocator<Heap<int, MinHeapOrder<int>>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the int-specialized binary heap.</summary>
    public sealed class QueueInIntHeap : SmallestFreeAllocatorLawTests<QueueSmallestFreeAllocator<IntMinBinaryHeap>>
    {
        protected override QueueSmallestFreeAllocator<IntMinBinaryHeap> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the pairing heap.</summary>
    public sealed class QueueInPairingHeap : SmallestFreeAllocatorLawTests<QueueSmallestFreeAllocator<PairingHeap<int, MinHeapOrder<int>>>>
    {
        protected override QueueSmallestFreeAllocator<PairingHeap<int, MinHeapOrder<int>>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the skew heap.</summary>
    public sealed class QueueInSkewHeap : SmallestFreeAllocatorLawTests<QueueSmallestFreeAllocator<SkewHeap<int, MinHeapOrder<int>>>>
    {
        protected override QueueSmallestFreeAllocator<SkewHeap<int, MinHeapOrder<int>>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the binomial heap.</summary>
    public sealed class QueueInBinomialHeap : SmallestFreeAllocatorLawTests<QueueSmallestFreeAllocator<BinomialHeap<int, MinHeapOrder<int>>>>
    {
        protected override QueueSmallestFreeAllocator<BinomialHeap<int, MinHeapOrder<int>>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the leftist heap.</summary>
    public sealed class QueueInLeftistHeap : SmallestFreeAllocatorLawTests<QueueSmallestFreeAllocator<LeftistHeap<int, MinHeapOrder<int>>>>
    {
        protected override QueueSmallestFreeAllocator<LeftistHeap<int, MinHeapOrder<int>>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the AVL tree.</summary>
    public sealed class OrderedInAvlTree : SmallestFreeAllocatorLawTests<OrderedSmallestFreeAllocator<AvlTree<int>>>
    {
        protected override OrderedSmallestFreeAllocator<AvlTree<int>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the treap.</summary>
    public sealed class OrderedInTreap : SmallestFreeAllocatorLawTests<OrderedSmallestFreeAllocator<Treap<int>>>
    {
        protected override OrderedSmallestFreeAllocator<Treap<int>> Create(int first) => new(first, new(new Random(TreapSeed)));
    }

    /// <summary>The general arm over the skip list.</summary>
    public sealed class OrderedInSkipList : SmallestFreeAllocatorLawTests<OrderedSmallestFreeAllocator<SkipList<int>>>
    {
        protected override OrderedSmallestFreeAllocator<SkipList<int>> Create(int first) => new(first, new(new Random(SkipListSeed)));
    }

    /// <summary>The general arm over the sorted array.</summary>
    public sealed class OrderedInSortedArray : SmallestFreeAllocatorLawTests<OrderedSmallestFreeAllocator<SortedArraySet<int>>>
    {
        protected override OrderedSmallestFreeAllocator<SortedArraySet<int>> Create(int first) => new(first, new());
    }

    /// <summary>The general arm over the unbalanced search tree.</summary>
    public sealed class OrderedInSearchTree : SmallestFreeAllocatorLawTests<OrderedSmallestFreeAllocator<BinarySearchTree<int>>>
    {
        protected override OrderedSmallestFreeAllocator<BinarySearchTree<int>> Create(int first) => new(first, new());
    }

    /// <summary>The scanned flags.</summary>
    public sealed class Scan : SmallestFreeAllocatorLawTests<ScanSmallestFreeAllocator>
    {
        protected override ScanSmallestFreeAllocator Create(int first) => new(first);
    }
}
