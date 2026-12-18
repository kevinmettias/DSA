using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Experiments.Declarations;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The bounded queues (program S; phase 5): the fixed array, the fixed-array deque restricted to a queue, and each
// queue with a cap - the circular queue, the linked queue and the two stacks restricted to a queue - each running
// BoundedQueueContractTests and the moving-average benchmark.
/// <summary>The bounded queue family's configurations.</summary>
[Family(typeof(IBoundedQueue<int>), LawSuite = "BoundedQueueContractTests", Benchmark = "BoundedQueueImplementationBenchmarks")]
public static class BoundedQueueConfigurations
{
    /// <summary>The bounded queue written directly.</summary>
    /// <param name="capacity">How many elements the queue holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("FixedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static BoundedQueue<int> FixedArray(int capacity) => new(capacity);

    /// <summary>The bounded deque restricted to a bounded queue.</summary>
    /// <param name="capacity">How many elements the queue holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("FixedArrayDeque", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static BoundedDequeAsBoundedQueue<int, BoundedDeque<int>> FixedArrayDeque(int capacity) =>
        new(new BoundedDeque<int>(capacity));

    /// <summary>The growing circular queue, capped.</summary>
    /// <param name="capacity">How many elements the queue holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("CappedCircular", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedQueue<int, DsaQueue> CappedCircular(int capacity) => new(capacity, new());

    /// <summary>The linked queue, capped.</summary>
    /// <param name="capacity">How many elements the queue holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("CappedLinked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedQueue<int, LinkedQueue<int>> CappedLinked(int capacity) => new(capacity, new());

    /// <summary>The two stacks restricted to a queue, capped.</summary>
    /// <param name="capacity">How many elements the queue holds.</param>
    /// <returns>An empty queue.</returns>
    [Configuration("CappedTwoStacks", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedQueue<int, DequeAsQueue<int, TwoStackDeque<int>>> CappedTwoStacks(int capacity) =>
        new(capacity, new(new TwoStackDeque<int>()));
}
