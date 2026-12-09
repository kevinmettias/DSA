using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The stack experiment (program S; ARCHITECTURE 21.10): one script of pushes and pops over every implementation
// of IStack through one generic loop - a deque restricted to a stack over the circular and the linked deque, and
// the array, linked and bounded stacks - against the same loop written over Stack directly, the baseline. The
// bounded stack is given room for the whole script, so it never refuses.
public class StackImplementationBenchmarks
{
    private int[] _script = null!;

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = InsertRemoveScript.Build(Steps);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> DirectOverStack() => SequenceRuns.DirectOverStack(new DsaStack(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Array() => SequenceRuns.OfStack(new DsaStack(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Linked() => SequenceRuns.OfStack(new LinkedStack<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsStackOverCircular() => SequenceRuns.OfStack(new DequeAsStack<int, Deque<int>>(new Deque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsStackOverLinked() => SequenceRuns.OfStack(new DequeAsStack<int, LinkedDeque<int>>(new LinkedDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsStackOverTwoStacks() => SequenceRuns.OfStack(new DequeAsStack<int, TwoStackDeque<int>>(new TwoStackDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsStackOverBlocks() => SequenceRuns.OfStack(new DequeAsStack<int, BlockDeque<int>>(new BlockDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsStackOverShifting() => SequenceRuns.OfStack(new DequeAsStack<int, ShiftingDeque<int>>(new ShiftingDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Bounded() => SequenceRuns.OfStack(new BoundedStack<int, FixedIndexedBuffer<int>>(new(new int[_script.Length]), _script.Length), _script);
}
