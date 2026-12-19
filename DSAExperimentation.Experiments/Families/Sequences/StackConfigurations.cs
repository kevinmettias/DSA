using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Experiments.Declarations;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The stacks (program S; phase 5): the deques restricted to stacks over the circular, linked, two-stack, block and
// shifting deques, the array, linked and bounded stacks, and the deque over three linked stacks restricted to a stack,
// each running StackContractTests; the benchmark's direct-over-Stack baseline is declared too and generated from its
// own non-generic arm template.
/// <summary>The stack family's configurations.</summary>
[Family(typeof(IStack<int>), LawSuite = "StackContractTests", Benchmark = "StackImplementationBenchmarks")]
public static class StackConfigurations
{
    /// <summary>The direct Stack baseline, outside the contract.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DirectOverStack", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true, Template = "Direct")]
    public static DsaStack DirectOverStack() => new();

    /// <summary>The circular deque restricted to a stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DequeAsStackOverCircular", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsStack<int, Deque<int>> DequeAsStackOverCircular() => new(new Deque<int>());

    /// <summary>The linked deque restricted to a stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DequeAsStackOverLinked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsStack<int, LinkedDeque<int>> DequeAsStackOverLinked() => new(new LinkedDeque<int>());

    /// <summary>The two-stack deque restricted to a stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DequeAsStackOverTwoStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsStack<int, TwoStackDeque<int>> DequeAsStackOverTwoStacks() => new(new TwoStackDeque<int>());

    /// <summary>The block deque restricted to a stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DequeAsStackOverBlocks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsStack<int, BlockDeque<int>> DequeAsStackOverBlocks() => new(new BlockDeque<int>());

    /// <summary>The shifting deque restricted to a stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DequeAsStackOverShifting", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DequeAsStack<int, ShiftingDeque<int>> DequeAsStackOverShifting() => new(new ShiftingDeque<int>());

    /// <summary>The dynamic-array stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("Array", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DsaStack Array() => new();

    /// <summary>The linked stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("Linked", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static LinkedStack<int> Linked() => new();

    /// <summary>The bounded stack over a fixed buffer.</summary>
    /// <param name="roomForAScript">How many items the fixed buffer holds.</param>
    /// <returns>An empty stack.</returns>
    [Configuration("Bounded", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static BoundedStack<int, FixedIndexedBuffer<int>> Bounded(int roomForAScript) => new(new(new int[roomForAScript]), roomForAScript);

    /// <summary>The deque over three linked stacks, restricted to a stack.</summary>
    /// <returns>An empty stack.</returns>
    [Configuration("DequeAsStackOverStackTriple", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static DequeAsStack<int, StackTripleDeque<int, LinkedStack<int>>> DequeAsStackOverStackTriple() =>
        new(new(new(), new(), new()));
}
