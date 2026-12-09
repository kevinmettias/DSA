using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The bounded-queue experiment (program S; ARCHITECTURE 21.10): the moving average of one seeded stream through
// BoundedQueueReadings over every implementation of IBoundedQueue - the fixed array (the baseline, BoundedQueue), the
// fixed-array deque restricted to a queue, and each queue with a cap: the circular queue, the linked queue and the two
// stacks restricted to a queue - at a narrow window and a wide one. Each row builds its queue inside the timed call.
public class BoundedQueueImplementationBenchmarks
{
    private const int Seed = 346;
    private const int StreamLength = 100_000;
    private const int ValueRange = 1_000;

    private int[] _values = [];

    [Params(8, 1_024)]
    public int Window { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, StreamLength).Select(_ => random.Next(ValueRange))];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public double[] FixedArray() => BoundedQueueReadings.MovingAveragesOf(new BoundedQueue<int>(Window), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public double[] FixedArrayDeque() =>
        BoundedQueueReadings.MovingAveragesOf(new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(Window)), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public double[] CappedCircular() => BoundedQueueReadings.MovingAveragesOf(new CappedQueue<int, DataStructures.Sequences.Deques.Queues.Queue<int>>(Window, new()), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public double[] CappedLinked() => BoundedQueueReadings.MovingAveragesOf(new CappedQueue<int, LinkedQueue<int>>(Window, new()), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public double[] CappedTwoStacks() =>
        BoundedQueueReadings.MovingAveragesOf(new CappedQueue<int, DequeAsQueue<int, TwoStackDeque<int>>>(Window, new(new TwoStackDeque<int>())), _values);
}
