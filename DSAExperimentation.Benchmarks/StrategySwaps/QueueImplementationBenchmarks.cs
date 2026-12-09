using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The queue experiment (program S; ARCHITECTURE 21.10): one script of enqueues and dequeues over every
// implementation of IQueue through one generic loop - a deque restricted to a queue over the circular and the
// linked deque, a queue composed from two array or two linked stacks, and the circular and linked queues - against
// the same loop written over Queue directly, the baseline, so the contract's dispatch is a row of its own. Each
// arm builds its structure empty, so growth is in every row.
public class QueueImplementationBenchmarks
{
    private int[] _script = null!;

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = InsertRemoveScript.Build(Steps);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> DirectOverQueue() => SequenceRuns.DirectOverQueue(new DsaQueue(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Circular() => SequenceRuns.OfQueue(new DsaQueue(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Linked() => SequenceRuns.OfQueue(new LinkedQueue<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsQueueOverCircular() => SequenceRuns.OfQueue(new DequeAsQueue<int, Deque<int>>(new Deque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsQueueOverLinked() => SequenceRuns.OfQueue(new DequeAsQueue<int, LinkedDeque<int>>(new LinkedDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsQueueOverTwoStacks() => SequenceRuns.OfQueue(new DequeAsQueue<int, TwoStackDeque<int>>(new TwoStackDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsQueueOverBlocks() => SequenceRuns.OfQueue(new DequeAsQueue<int, BlockDeque<int>>(new BlockDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> DequeAsQueueOverShifting() => SequenceRuns.OfQueue(new DequeAsQueue<int, ShiftingDeque<int>>(new ShiftingDeque<int>()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> StackPairOverArrayStacks() => SequenceRuns.OfQueue(new StackPairQueue<int, DsaStack>(new DsaStack(), new DsaStack()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> StackPairOverLinkedStacks() => SequenceRuns.OfQueue(new StackPairQueue<int, LinkedStack<int>>(new LinkedStack<int>(), new LinkedStack<int>()), _script);
}
