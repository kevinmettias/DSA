using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Mechanisms.RateLimiters;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The sliding-window limiter experiment (program S; ARCHITECTURE 21.10): one seeded stream of request moments, a few
// requests a moment, through RateLimitReadings over every implementation of ISlidingWindowLimiter - the ring of slots
// (the baseline, SlidingWindowLimiter), the ring keeping a running total, and the log of admission moments in the fixed-array queue, the bounded deque
// restricted to a queue and the linked queue with a cap - at the two corners of the tradeoff their comments describe.
// Each row builds its limiter inside the timed call.
public class SlidingWindowLimiterBenchmarks
{
    private const int Seed = 362;
    private const int Requests = 50_000;
    private const int StepOdds = 3;
    private const int ShortWindow = 16;
    private const int LargeLimit = 1_024;
    private const int LongWindow = 4_096;
    private const int SmallLimit = 16;

    private int[] _moments = [];
    private int _window;
    private int _limit;

    [Params(LimiterShape.ShortWindowLargeLimit, LimiterShape.LongWindowSmallLimit)]
    public LimiterShape Shape { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        (_window, _limit) = (LongWindow, SmallLimit);

        if (Shape == LimiterShape.ShortWindowLargeLimit)
        {
            (_window, _limit) = (ShortWindow, LargeLimit);
        }

        _moments = MomentsOf(new Random(Seed));
    }

    // Request moments a few to a moment: each request moves time on by one with odds of one in three.
    private static int[] MomentsOf(Random random)
    {
        var moments = new int[Requests];
        var now = 0;

        for (var request = 0; request < Requests; request++)
        {
            if (random.Next(StepOdds) == 0)
            {
                now++;
            }

            moments[request] = now;
        }

        return moments;
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public bool[] Ring() => RateLimitReadings.AdmittedOf(new SlidingWindowLimiter(_limit, _window), _moments);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] RunningTotalRing() => RateLimitReadings.AdmittedOf(new RunningTotalRingLimiter(_limit, _window), _moments);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] LogInFixedArray() => RateLimitReadings.AdmittedOf(new SlidingWindowLogLimiter<BoundedQueue<int>>(new BoundedQueue<int>(_limit), _window), _moments);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] LogInBoundedDeque() =>
        RateLimitReadings.AdmittedOf(
            new SlidingWindowLogLimiter<BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>>(new(new BoundedDeque<int>(_limit)), _window), _moments);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] LogInCappedLinkedQueue() =>
        RateLimitReadings.AdmittedOf(new SlidingWindowLogLimiter<CappedQueue<int, LinkedQueue<int>>>(new(_limit, new()), _window), _moments);
}
