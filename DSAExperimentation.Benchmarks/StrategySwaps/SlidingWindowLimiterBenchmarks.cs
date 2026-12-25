using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;
using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The sliding-window limiter experiment (program S; ARCHITECTURE 21.10): one seeded stream of request moments, a few
// requests a moment, through RateLimitReadings over every implementation of ISlidingWindowLimiter - the ring of slots
// (the baseline, SlidingWindowLimiter), the ring keeping a running total, and the log of admission moments in the fixed-array queue, the bounded deque
// restricted to a queue and the linked queue with a cap - at the two corners of the tradeoff their comments describe.
// Each row builds its limiter inside the timed call.
// Its arms are generated from SlidingWindowLimiterConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the limiter, the declared baseline marked so; this class keeps the request stream.
[ArmConfigurations(typeof(SlidingWindowLimiterConfigurations))]
public partial class SlidingWindowLimiterBenchmarks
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

    private int Limit => _limit;

    private int WindowLength => _window;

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

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TLimiter>(TLimiter configuration)
        where TLimiter : ISlidingWindowLimiter =>
        RateLimitReadings.AdmittedOf(configuration, _moments);
}
