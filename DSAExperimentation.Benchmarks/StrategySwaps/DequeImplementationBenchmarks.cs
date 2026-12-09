using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The deque experiment (program S; ARCHITECTURE 21.10): one seeded script over both ends run through every
// implementation of IDeque - the circular buffer (the baseline), the linked list, the two stacks, the blocks and the
// shifting list, whose front operations shift every item. Each arm starts empty, so growth is in every row.
public class DequeImplementationBenchmarks
{
    private DequeOperation[] _script = null!;

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = DequeEndsScript.Build(Steps);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> Circular() => DequeRun.Of(new Deque<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Linked() => DequeRun.Of(new LinkedDeque<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> TwoStacks() => DequeRun.Of(new TwoStackDeque<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Blocks() => DequeRun.Of(new BlockDeque<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Shifting() => DequeRun.Of(new ShiftingDeque<int>(), _script);
}
