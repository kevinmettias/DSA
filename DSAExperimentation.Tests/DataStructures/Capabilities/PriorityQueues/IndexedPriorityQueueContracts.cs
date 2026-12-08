using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The decrease-key queue's configurations, each running IndexedPriorityQueueContractTests: IndexedHeap under
// both orders, and KeyedIndexedHeap over hashed and over stamped dense maps.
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
