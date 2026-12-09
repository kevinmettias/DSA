using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The bounded queue's configurations, each running BoundedQueueContractTests (program S): the bounded deque
// restricted to a bounded queue, and BoundedQueue written directly.
public static partial class BoundedQueueContracts
{
    /// <summary>The bounded deque restricted to a bounded queue.</summary>
    public sealed class BoundedDequeRestricted : BoundedQueueContractTests<BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>>
    {
        protected override BoundedDequeAsBoundedQueue<int, BoundedDeque<int>> Create(int capacity) => new(new BoundedDeque<int>(capacity));
    }

    /// <summary>The bounded queue.</summary>
    public sealed class Direct : BoundedQueueContractTests<BoundedQueue<int>>
    {
        protected override BoundedQueue<int> Create(int capacity) => new(capacity);
    }
}
