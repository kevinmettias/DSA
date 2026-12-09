using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The bounded queue's configurations, each running BoundedQueueContractTests (program S): the bounded deque
// restricted to a bounded queue, BoundedQueue written directly, and since the bounded family's arms any queue with a cap:
// the circular queue, the linked queue and the two stacks restricted to a queue.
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

    /// <summary>The growing circular queue, capped.</summary>
    public sealed class CappedCircular : BoundedQueueContractTests<CappedQueue<int, DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>>>
    {
        protected override CappedQueue<int, DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The linked queue, capped.</summary>
    public sealed class CappedLinked : BoundedQueueContractTests<CappedQueue<int, LinkedQueue<int>>>
    {
        protected override CappedQueue<int, LinkedQueue<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The two stacks restricted to a queue, capped.</summary>
    public sealed class CappedTwoStacks : BoundedQueueContractTests<CappedQueue<int, DequeAsQueue<int, TwoStackDeque<int>>>>
    {
        protected override CappedQueue<int, DequeAsQueue<int, TwoStackDeque<int>>> Create(int capacity) => new(capacity, new(new TwoStackDeque<int>()));
    }
}
