using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// Meld's configurations, each running MeldablePriorityQueueContractTests: the three linked heaps under both
// orders.
public static partial class MeldablePriorityQueueContracts
{
    public sealed class PairingHeapMeldByMinimum : MeldablePriorityQueueContractTests<PairingHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override PairingHeap<int, MinHeapOrder<int>> Create() => new();
    }

    public sealed class PairingHeapMeldByMaximum : MeldablePriorityQueueContractTests<PairingHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override PairingHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    public sealed class LeftistHeapMeldByMinimum : MeldablePriorityQueueContractTests<LeftistHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override LeftistHeap<int, MinHeapOrder<int>> Create() => new();
    }

    public sealed class LeftistHeapMeldByMaximum : MeldablePriorityQueueContractTests<LeftistHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override LeftistHeap<int, MaxHeapOrder<int>> Create() => new();
    }

    public sealed class SkewHeapMeldByMinimum : MeldablePriorityQueueContractTests<SkewHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
    {
        protected override SkewHeap<int, MinHeapOrder<int>> Create() => new();
    }

    public sealed class SkewHeapMeldByMaximum : MeldablePriorityQueueContractTests<SkewHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
    {
        protected override SkewHeap<int, MaxHeapOrder<int>> Create() => new();
    }
}
