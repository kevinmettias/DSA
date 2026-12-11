using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The deque composed over any stacks (program S, R8), restricted to a queue: the composition held to the queue's laws
// too, beside StackPairQueue, the queue the same stacks compose directly.
public static partial class QueueContracts
{
    /// <summary>The deque over three array stacks, restricted to a queue.</summary>
    public sealed class DequeAsQueueOverStackTriple : QueueContractTests<DequeAsQueue<int, StackTripleDeque<int, ArrayStack>>>
    {
        protected override DequeAsQueue<int, StackTripleDeque<int, ArrayStack>> Create() => new(new(new(), new(), new()));
    }
}
