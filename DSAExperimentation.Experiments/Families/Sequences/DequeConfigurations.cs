using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Experiments.Declarations;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The deques (program S; phase 5): the circular and linked deques, the two-stack and block deques, the shifting list
// and the deque composed over three array, linked or deque-based stacks, each running DequeContractTests. Six are
// benchmarked; the two composed over linked stacks and over circular deques restricted to stacks are law only.
/// <summary>The deque family's configurations.</summary>
[Family(typeof(IDeque<int>), LawSuite = "DequeContractTests", Benchmark = "DequeImplementationBenchmarks")]
public static class DequeConfigurations
{
    /// <summary>The circular deque.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("Circular", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static Deque<int> Circular() => new();

    /// <summary>The linked deque.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("Linked", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static LinkedDeque<int> Linked() => new();

    /// <summary>The deque as two stacks.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("TwoStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static TwoStackDeque<int> TwoStacks() => new();

    /// <summary>The block deque.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("Blocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static BlockDeque<int> Blocks() => new();

    /// <summary>The shifting list.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("Shifting", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ShiftingDeque<int> Shifting() => new();

    /// <summary>The deque over three array stacks.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("StackTriple", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static StackTripleDeque<int, ArrayStack> StackTriple() => new(new(), new(), new());

    /// <summary>The deque over three linked stacks.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("StackTripleOverLinkedStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static StackTripleDeque<int, LinkedStack<int>> StackTripleOverLinkedStacks() => new(new(), new(), new());

    /// <summary>The deque over three circular deques restricted to stacks.</summary>
    /// <returns>An empty deque.</returns>
    [Configuration("StackTripleOverDequeStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static StackTripleDeque<int, DequeAsStack<int, Deque<int>>> StackTripleOverDequeStacks() =>
        new(new(new Deque<int>()), new(new Deque<int>()), new(new Deque<int>()));
}
