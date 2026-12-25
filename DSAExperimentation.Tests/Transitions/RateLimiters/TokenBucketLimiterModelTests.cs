using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// A differential test of the token bucket (the review's rate-limiter family): a seeded stream of
// admissions at nondecreasing caller-named times must answer exactly as a model of the stated rule -
// the bucket starts full, refills one whole token per units-per-token elapsed with the remainder
// carried while below its burst and dropped when the burst caps a refill, never rises above its
// burst, and an admission spends a token or is refused without one. Several burst and refill pairs
// are exercised, since the remainder's carry is what a slow caller's fractional progress depends on.
// The model once kept the remainder through a cap, as the bucket did, so the two agreed on a defect;
// TokenBucketLimiterLaws now holds the bucket to GCRA and to the burst-plus-rate bound as well.
public sealed partial class TokenBucketLimiterModelTests
{
    private const int OpCount = 200;

    [Fact]
    public void TokenBucket_AgreesWithItsModel()
    {
        foreach (var (burst, unitsPerToken, seed) in Configurations())
        {
            AssertDifferential(
                new TokenBucketLimiter(burst, unitsPerToken),
                new BucketModel(burst, unitsPerToken),
                seed);
        }
    }

    private static void AssertDifferential(TokenBucketLimiter limiter, BucketModel model, int seed)
    {
        var random = new Random(seed);
        var now = 0;

        for (var op = 0; op < OpCount; op++)
        {
            now += random.Next(0, 4);
            Assert.Equal(model.TryAdmit(now), limiter.TryAdmit(now));
        }
    }

    private static (int Burst, int UnitsPerToken, int Seed)[] Configurations() =>
    [
        (Burst: 1, UnitsPerToken: 1, Seed: 101),
        (Burst: 3, UnitsPerToken: 2, Seed: 202),
        (Burst: 5, UnitsPerToken: 3, Seed: 303),
        (Burst: 2, UnitsPerToken: 5, Seed: 404),
    ];

    // The rule as fields: whole tokens for every units-per-token of elapsed time, the remainder kept,
    // the level capped at the burst, and an admission spending one.
    private sealed class BucketModel(int burst, int unitsPerToken)
    {
        private readonly int _burst = burst;
        private readonly int _unitsPerToken = unitsPerToken;
        private int _tokens = burst;
        private int _unitsTowardsToken;
        private int? _latest;

        public bool TryAdmit(int now)
        {
            if (_latest is { } latest)
            {
                _unitsTowardsToken += now - latest;
                var gained = _unitsTowardsToken / _unitsPerToken;

                _unitsTowardsToken -= gained * _unitsPerToken;

                if (_tokens + gained >= _burst)
                {
                    (_tokens, _unitsTowardsToken) = (_burst, 0);
                }
                else
                {
                    _tokens += gained;
                }
            }

            _latest = now;

            if (_tokens == 0)
            {
                return false;
            }

            _tokens--;
            return true;
        }
    }
}
