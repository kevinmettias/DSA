using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The token-bucket laws over ITokenBucketLimiter (the review of 2026-12-09), run by the bucket and by GCRA: seeded streams
// at nondecreasing times - a few events a moment, and idle gaps of several intervals - answer exactly as the GCRA model;
// no interval of length L holds more than burst + floor(L / T) admissions, the bound the bucket's old remainder broke;
// after an idle spell the burst is admitted and the next event waits a whole interval; and time may not run backwards.
public abstract class TokenBucketLimiterLawTests<TLimiter>
    where TLimiter : ITokenBucketLimiter
{
    private const int EventsPerStream = 300;
    private const int Seed = 4507;

    [Fact]
    public void TryAdmit_SeededStreams_AnswerAsTheGcraModel()
    {
        foreach (var (burst, unitsPerToken) in Shapes())
        {
            var limiter = Create(burst, unitsPerToken);
            var model = new GcraModel(burst, unitsPerToken);

            foreach (var now in MomentsOf(unitsPerToken))
            {
                Assert.Equal(model.TryAdmit(now), limiter.TryAdmit(now));
            }
        }
    }

    [Fact]
    public void TryAdmit_SeededStreams_NeverExceedTheBurstPlusTheRateInAnyInterval()
    {
        foreach (var (burst, unitsPerToken) in Shapes())
        {
            var limiter = Create(burst, unitsPerToken);
            var admitted = MomentsOf(unitsPerToken).Where(limiter.TryAdmit).ToArray();

            Assert.True(IsWithinTheBound(admitted, burst, unitsPerToken));
        }
    }

    // Burst 1, one token per 10 units: admitted at 0 and at 25, refused at 30 - five units after 25, not ten - and
    // admitted at 35. The bucket that kept 25's five spare units admitted at 30.
    [Fact]
    public void TryAdmit_AfterAnIdleSpell_WaitsAWholeIntervalAfterTheBurst()
    {
        var limiter = Create(1, 10);

        Assert.Equal([true, true, false, true], new[] { 0, 25, 30, 35 }.Select(limiter.TryAdmit).ToArray());
    }

    [Fact]
    public void TryAdmit_AnEarlierTimeThanOneNamed_IsRefused()
    {
        var limiter = Create(2, 3);
        limiter.TryAdmit(5);

        Assert.Throws<ArgumentOutOfRangeException>(() => limiter.TryAdmit(4));
    }

    protected abstract TLimiter Create(int burst, int unitsPerToken);

    private static (int Burst, int UnitsPerToken)[] Shapes() => [(1, 1), (1, 10), (3, 4), (4, 7), (8, 2)];

    // Several events a moment, steps of one or two, and idle gaps of a few intervals and a remainder.
    private static int[] MomentsOf(int unitsPerToken)
    {
        var random = new Random(Seed + unitsPerToken);
        var moments = new int[EventsPerStream];
        var now = 0;

        for (var index = 0; index < moments.Length; index++)
        {
            now += random.Next(5) switch
            {
                0 => random.Next(2, 6) * unitsPerToken + random.Next(unitsPerToken),
                1 => 1,
                2 => 2,
                _ => 0,
            };
            moments[index] = now;
        }

        return moments;
    }

    // Every run of admissions from one to another fits burst + floor(span / unitsPerToken).
    private static bool IsWithinTheBound(int[] admitted, int burst, int unitsPerToken)
    {
        for (var first = 0; first < admitted.Length; first++)
        {
            for (var last = first; last < admitted.Length; last++)
            {
                if (last - first + 1 > burst + (admitted[last] - admitted[first]) / unitsPerToken)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // GCRA as two fields: the theoretical arrival time of the next conforming event, unset until the first.
    private sealed class GcraModel(int burst, int unitsPerToken)
    {
        private readonly long _tolerance = (long)(burst - 1) * unitsPerToken;
        private long? _arrival;

        public bool TryAdmit(int now)
        {
            var arrival = _arrival ?? now;

            if (now < arrival - _tolerance)
            {
                return false;
            }

            _arrival = Math.Max(arrival, now) + unitsPerToken;
            return true;
        }
    }
}
