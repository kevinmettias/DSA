using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Experiments.Declarations;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The queues (program S; phase 5): the deques restricted to queues over the circular, linked, two-stack, block and
// shifting deques, the queues composed from two stack pairs, and the circular and linked queues written directly, each
// running QueueContractTests; the benchmark's direct-over-Queue baseline is declared too and generated from its own
// non-generic arm template.
/// <summary>The queue family's configurations.</summary>
[Family(typeof(IQueue<int>), LawSuite = "QueueContractTests", Benchmark = "QueueImplementationBenchmarks")]
public static class QueueConfigurations
{
    /// <summary>The direct Queue baseline, outside the contract.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DirectOverQueue", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true, Template = "Direct")]
    public static DsaQueue DirectOverQueue() => new();

    /// <summary>The circular deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverCircular", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsQueue<int, Deque<int>> DequeAsQueueOverCircular() => new(new Deque<int>());

    /// <summary>The linked deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverLinked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsQueue<int, LinkedDeque<int>> DequeAsQueueOverLinked() => new(new LinkedDeque<int>());

    /// <summary>The two-stack deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverTwoStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsQueue<int, TwoStackDeque<int>> DequeAsQueueOverTwoStacks() => new(new TwoStackDeque<int>());

    /// <summary>The block deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverBlocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsQueue<int, BlockDeque<int>> DequeAsQueueOverBlocks() => new(new BlockDeque<int>());

    /// <summary>The shifting deque restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverShifting", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsQueue<int, ShiftingDeque<int>> DequeAsQueueOverShifting() => new(new ShiftingDeque<int>());

    /// <summary>Two array stacks composed into a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("StackPairOverArrayStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static StackPairQueue<int, ArrayStack> StackPairOverArrayStacks() => new(new ArrayStack(), new ArrayStack());

    /// <summary>Two linked stacks composed into a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("StackPairOverLinkedStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static StackPairQueue<int, LinkedStack<int>> StackPairOverLinkedStacks() => new(new LinkedStack<int>(), new LinkedStack<int>());

    /// <summary>The circular queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("Circular", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DsaQueue Circular() => new();

    /// <summary>The linked queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("Linked", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static LinkedQueue<int> Linked() => new();

    /// <summary>The deque over three array stacks, restricted to a queue.</summary>
    /// <returns>An empty queue.</returns>
    [Configuration("DequeAsQueueOverStackTriple", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static DequeAsQueue<int, StackTripleDeque<int, ArrayStack>> DequeAsQueueOverStackTriple() => new(new(new(), new(), new()));
}
