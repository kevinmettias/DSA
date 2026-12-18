using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The bounded-queue experiment (program S; ARCHITECTURE 21.10): the moving average of one seeded stream through
// BoundedQueueReadings over every implementation of IBoundedQueue - the fixed array (the baseline, BoundedQueue), the
// fixed-array deque restricted to a queue, and each queue with a cap: the circular queue, the linked queue and the two
// stacks restricted to a queue - at a narrow window and a wide one. Each row builds its queue inside the timed call.
// Its arms are generated from BoundedQueueConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the queue, the declared baseline marked so; this class keeps the workload and window.
[ArmConfigurations(typeof(BoundedQueueConfigurations))]
public partial class BoundedQueueImplementationBenchmarks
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

    private int Capacity => Window;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private double[] Arm<TQueue>(TQueue configuration)
        where TQueue : IBoundedQueue<int> =>
        BoundedQueueReadings.MovingAveragesOf(configuration, _values);
}
