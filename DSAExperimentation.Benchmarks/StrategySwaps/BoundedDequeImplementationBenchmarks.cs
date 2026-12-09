using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The bounded-deque experiment (program S; ARCHITECTURE 21.10): each window's maximum over one seeded sequence, through
// BoundedDequeReadings over every implementation of IBoundedDeque - the fixed array of the window's width (the
// baseline, BoundedDeque) and each deque with a cap: the circular buffer, the two stacks, the blocks, the linked list
// and the shifting list - at a narrow window and a wide one. Each row builds its deque inside the timed call.
public class BoundedDequeImplementationBenchmarks
{
    private const int Seed = 239;
    private const int Length = 100_000;

    private int[] _values = [];

    [Params(8, 1_024)]
    public int Width { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] FixedArray() => BoundedDequeReadings.WindowMaximaOf(new BoundedDeque<int>(Width), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CappedCircular() => BoundedDequeReadings.WindowMaximaOf(new CappedDeque<int, Deque<int>>(Width, new()), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CappedTwoStacks() => BoundedDequeReadings.WindowMaximaOf(new CappedDeque<int, TwoStackDeque<int>>(Width, new()), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CappedBlocks() => BoundedDequeReadings.WindowMaximaOf(new CappedDeque<int, BlockDeque<int>>(Width, new()), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CappedLinked() => BoundedDequeReadings.WindowMaximaOf(new CappedDeque<int, LinkedDeque<int>>(Width, new()), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CappedShifting() => BoundedDequeReadings.WindowMaximaOf(new CappedDeque<int, ShiftingDeque<int>>(Width, new()), _values, Width);
}
