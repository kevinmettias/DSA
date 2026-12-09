using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The decrease-key queue's configurations, each running IndexedPriorityQueueContractTests: IndexedHeap under
// both orders, KeyedIndexedHeap over hashed and over stamped dense maps, the general tree heap over binary and
// 4-ary shapes, and the scanned queue under both orders (program S).
public static partial class IndexedPriorityQueueContracts
{
    public sealed class IndexedHeapByMinimumContract : IndexedPriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Create() => new IndexedHeap<int, MinHeapOrder<int>>(Keys);
    }

    public sealed class IndexedHeapByMaximumContract : IndexedPriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IIndexedPriorityQueue<int, int, MaxHeapOrder<int>> Create() => new IndexedHeap<int, MaxHeapOrder<int>>(Keys);
    }

    /// <summary>The general tree heap over the binary shape.</summary>
    public sealed class TreeHeapOverBinaryShapeContract : IndexedPriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Create() => new IndexedTreeHeap<int, MinHeapOrder<int>, BinaryHeapIndex>(Keys, default);
    }

    /// <summary>The general tree heap over a 4-ary shape.</summary>
    public sealed class TreeHeapOverFourAryShapeContract : IndexedPriorityQueueContractTests<MaxHeapOrder<int>>
    {
        private const int Arity = 4;

        protected override IIndexedPriorityQueue<int, int, MaxHeapOrder<int>> Create() => new IndexedTreeHeap<int, MaxHeapOrder<int>, DaryHeapIndex>(Keys, new(Arity));
    }

    /// <summary>The scanned queue under the minimum order.</summary>
    public sealed class ScanIndexedQueueByMinimumContract : IndexedPriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Create() => new ScanIndexedQueue<int, MinHeapOrder<int>>(Keys);
    }

    /// <summary>The scanned queue under the maximum order.</summary>
    public sealed class ScanIndexedQueueByMaximumContract : IndexedPriorityQueueContractTests<MaxHeapOrder<int>>
    {
        protected override IIndexedPriorityQueue<int, int, MaxHeapOrder<int>> Create() => new ScanIndexedQueue<int, MaxHeapOrder<int>>(Keys);
    }

    public sealed class KeyedIndexedHeapOverHashedMapsContract : IndexedPriorityQueueContractTests<MinHeapOrder<int>>
    {
        protected override IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Create() =>
            new KeyedIndexedHeap<int, int, MinHeapOrder<int>, GrowableIndexedBuffer<int>, HashVertexMap<int, int>, HashVertexMap<int, int>>(new(), new(), new());
    }

    public sealed class KeyedIndexedHeapOverStampedMapsContract : IndexedPriorityQueueContractTests<MaxHeapOrder<int>>
    {
        private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, Keys)]);

        protected override IIndexedPriorityQueue<int, int, MaxHeapOrder<int>> Create() =>
            new KeyedIndexedHeap<int, int, MaxHeapOrder<int>, SegmentedIndexedBuffer<int>,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>, StampedDenseVertexMap<int, int, ArrayVertices<int>>>(
                new SegmentedIndexedBuffer<int>(3), new(Universe), new(Universe));
    }
}
