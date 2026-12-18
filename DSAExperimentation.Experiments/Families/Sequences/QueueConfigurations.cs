using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Experiments.Declarations;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The queues (program S; phase 5): the deques restricted to queues over the circular and linked deques, the queues
// composed from two stacks, and the circular and linked queues written directly, each running QueueContractTests.
// The benchmark's baseline is written directly over Queue rather than through the contract, so this family declares
// its law configurations only.
/// <summary>The queue family's configurations.</summary>
[Family(typeof(IQueue<int>), LawSuite = "QueueContractTests")]
public static class QueueConfigurations
{
    /// <summary>The circular deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverCircular", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static DequeAsQueue<int, Deque<int>> DequeAsQueueOverCircular() => new(new Deque<int>());

    /// <summary>The linked deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverLinked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static DequeAsQueue<int, LinkedDeque<int>> DequeAsQueueOverLinked() => new(new LinkedDeque<int>());

    /// <summary>Two array stacks composed into a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("StackPairOverArrayStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static StackPairQueue<int, ArrayStack> StackPairOverArrayStacks() => new(new ArrayStack(), new ArrayStack());

    /// <summary>Two linked stacks composed into a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("StackPairOverLinkedStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static StackPairQueue<int, LinkedStack<int>> StackPairOverLinkedStacks() => new(new LinkedStack<int>(), new LinkedStack<int>());

    /// <summary>The circular queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("Circular", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static DsaQueue Circular() => new();

    /// <summary>The linked queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("Linked", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static LinkedQueue<int> Linked() => new();

    /// <summary>The deque over three array stacks, restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverStackTriple", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static DequeAsQueue<int, StackTripleDeque<int, ArrayStack>> DequeAsQueueOverStackTriple() => new(new(new(), new(), new()));
}
