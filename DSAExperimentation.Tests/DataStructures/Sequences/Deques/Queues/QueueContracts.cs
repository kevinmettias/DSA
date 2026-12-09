using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The queue's configurations, each running QueueContractTests (program S), from general to dedicated: a deque
// restricted to a queue over the circular and the linked deque, a queue composed from two stacks over array and
// linked stacks, and the circular and linked queues written directly.
public static partial class QueueContracts
{
    /// <summary>The circular deque restricted to a queue.</summary>
    public sealed class DequeAsQueueOverCircular : QueueContractTests<DequeAsQueue<int, Deque<int>>>
    {
        protected override DequeAsQueue<int, Deque<int>> Create() => new(new Deque<int>());
    }

    /// <summary>The linked deque restricted to a queue.</summary>
    public sealed class DequeAsQueueOverLinked : QueueContractTests<DequeAsQueue<int, LinkedDeque<int>>>
    {
        protected override DequeAsQueue<int, LinkedDeque<int>> Create() => new(new LinkedDeque<int>());
    }

    /// <summary>Two array stacks composed into a queue.</summary>
    public sealed class StackPairOverArrayStacks : QueueContractTests<StackPairQueue<int, DsaStack>>
    {
        protected override StackPairQueue<int, DsaStack> Create() => new(new DsaStack(), new DsaStack());
    }

    /// <summary>Two linked stacks composed into a queue.</summary>
    public sealed class StackPairOverLinkedStacks : QueueContractTests<StackPairQueue<int, LinkedStack<int>>>
    {
        protected override StackPairQueue<int, LinkedStack<int>> Create() => new(new LinkedStack<int>(), new LinkedStack<int>());
    }

    /// <summary>The circular queue.</summary>
    public sealed class Circular : QueueContractTests<DsaQueue>
    {
        protected override DsaQueue Create() => new();
    }

    /// <summary>The linked queue.</summary>
    public sealed class Linked : QueueContractTests<LinkedQueue<int>>
    {
        protected override LinkedQueue<int> Create() => new();
    }
}
