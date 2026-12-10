using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The deadline experiment (program S; ARCHITECTURE 21.10): one seeded timer script - each timer due within the horizon
// of its moment, moments advancing up to two units a timer - replayed through DeadlineReadings over every
// implementation of IDeadlineQueue: the library's binary heap fixed (the baseline, DeadlineQueue), the entries in the
// same binary heap behind the general queue, the entries in a pairing, skew and binomial heap, the ring of buckets over
// the horizon, and the scanned list, at a short horizon and a long one. The general queue over the baseline's own heap
// prices the boundary alone (the review of 2026-12-09, its intermediate rungs), so the other heaps' ratios to it are
// the heap's. Each row builds its queue inside the timed call; the scanned list costs the pending timers a take, which
// bounds the sizes.
public class DeadlineQueueImplementationBenchmarks
{
    private const int Seed = 4242;
    private const int Timers = 50_000;
    private const int LongestStep = 3;

    private (int Item, int Deadline, int Now)[] _timers = [];

    [Params(16, 1_024)]
    public int Horizon { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        var now = 0;
        _timers = new (int Item, int Deadline, int Now)[Timers];

        for (var timer = 0; timer < Timers; timer++)
        {
            now += random.Next(LongestStep);
            _timers[timer] = (timer, now + random.Next(Horizon + 1), now);
        }
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> BinaryHeapFixed() => DeadlineReadings.FiredOf<DeadlineQueue<int>, int>(new DeadlineQueue<int>(), _timers);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> BinaryHeapEntries() =>
        DeadlineReadings.FiredOf<PriorityDeadlineQueue<int, Heap<DeadlineEntry<int>, DeadlineOrder<int>>>, int>(new(new()), _timers);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> PairingHeapEntries() =>
        DeadlineReadings.FiredOf<PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>, int>(new(new()), _timers);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> SkewHeapEntries() =>
        DeadlineReadings.FiredOf<PriorityDeadlineQueue<int, SkewHeap<DeadlineEntry<int>, DeadlineOrder<int>>>, int>(new(new()), _timers);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> BinomialHeapEntries() =>
        DeadlineReadings.FiredOf<PriorityDeadlineQueue<int, BinomialHeap<DeadlineEntry<int>, DeadlineOrder<int>>>, int>(new(new()), _timers);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Buckets() => DeadlineReadings.FiredOf<BucketedDeadlineQueue<int>, int>(new BucketedDeadlineQueue<int>(Horizon), _timers);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> ScannedList() => DeadlineReadings.FiredOf<ScanDeadlineQueue<int>, int>(new ScanDeadlineQueue<int>(), _timers);
}
