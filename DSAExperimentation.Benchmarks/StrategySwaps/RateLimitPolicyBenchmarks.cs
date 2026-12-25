using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;
using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The rate-limiting policies compared under the broad contract (the review of 2026-12-09, its rate-limiting interface):
// one seeded stream of bursty requests - a burst at one moment, then an idle gap - through RateLimitReadings over the
// token bucket (the baseline), GCRA, which answers exactly as the bucket from one number of state, and the sliding window
// with a running total at the same average rate, which answers differently by design: it forgets an admission one window
// later, where the bucket admits a burst and then one event per interval. The window's limit and length set the bucket's
// burst and interval - a burst of the limit and one token per length / limit units - so the policies hold one average
// rate and differ in how they spread it. Each row builds its limiter inside the timed call.
// Its arms are generated from RateLimitPolicyConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the limiter, the declared baseline marked so; this class keeps the request stream.
[ArmConfigurations(typeof(RateLimitPolicyConfigurations))]
public partial class RateLimitPolicyBenchmarks
{
    private const int Seed = 707;
    private const int Bursts = 5_000;
    private const int LongestBurst = 24;
    private const int LongestGap = 64;

    private int[] _moments = [];

    // The bucket's interval at the window's average rate: the limit spread over the window.
    private int UnitsPerToken => Window / Limit;

    [Params(16, 64)]
    public int Limit { get; set; }

    [Params(256, 4_096)]
    public int Window { get; set; }

    private int Burst => Limit;

    private int WindowLength => Window;

    [GlobalSetup]
    public void Setup() => _moments = MomentsOf(new Random(Seed));

    // Bursts of up to LongestBurst requests at one moment, each followed by an idle gap of up to LongestGap moments.
    private static int[] MomentsOf(Random random)
    {
        var moments = new List<int>();
        var now = 0;

        for (var burst = 0; burst < Bursts; burst++)
        {
            var size = random.Next(1, LongestBurst + 1);

            for (var request = 0; request < size; request++)
            {
                moments.Add(now);
            }

            now += random.Next(1, LongestGap + 1);
        }

        return [.. moments];
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TLimiter>(TLimiter configuration)
        where TLimiter : IRateLimiter =>
        RateLimitReadings.AdmittedOf(configuration, _moments);
}
