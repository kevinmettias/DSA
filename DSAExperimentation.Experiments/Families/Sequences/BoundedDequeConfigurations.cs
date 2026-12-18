using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The bounded deques (program S; phase 5): the fixed array and every deque with a cap - the circular buffer, the two
// stacks, the blocks, the linked list and the shifting list - each running BoundedDequeContractTests and the window
// maxima benchmark.
/// <summary>The bounded deque family's configurations.</summary>
[Family(typeof(IBoundedDeque<int>), LawSuite = "BoundedDequeContractTests", Benchmark = "BoundedDequeImplementationBenchmarks")]
public static class BoundedDequeConfigurations
{
    /// <summary>The fixed array of exactly the capacity.</summary>
    /// <param name="capacity">How many elements the deque holds.</param>
    /// <returns>An empty deque.</returns>
    [Configuration("FixedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static BoundedDeque<int> FixedArray(int capacity) => new(capacity);

    /// <summary>The growing circular buffer, capped.</summary>
    /// <param name="capacity">How many elements the deque holds.</param>
    /// <returns>An empty deque.</returns>
    [Configuration("CappedCircular", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedDeque<int, Deque<int>> CappedCircular(int capacity) => new(capacity, new());

    /// <summary>The two stacks, capped.</summary>
    /// <param name="capacity">How many elements the deque holds.</param>
    /// <returns>An empty deque.</returns>
    [Configuration("CappedTwoStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedDeque<int, TwoStackDeque<int>> CappedTwoStacks(int capacity) => new(capacity, new());

    /// <summary>The blocks, capped.</summary>
    /// <param name="capacity">How many elements the deque holds.</param>
    /// <returns>An empty deque.</returns>
    [Configuration("CappedBlocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedDeque<int, BlockDeque<int>> CappedBlocks(int capacity) => new(capacity, new());

    /// <summary>The linked list, capped.</summary>
    /// <param name="capacity">How many elements the deque holds.</param>
    /// <returns>An empty deque.</returns>
    [Configuration("CappedLinked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedDeque<int, LinkedDeque<int>> CappedLinked(int capacity) => new(capacity, new());

    /// <summary>The shifting list, capped.</summary>
    /// <param name="capacity">How many elements the deque holds.</param>
    /// <returns>An empty deque.</returns>
    [Configuration("CappedShifting", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CappedDeque<int, ShiftingDeque<int>> CappedShifting(int capacity) => new(capacity, new());
}
