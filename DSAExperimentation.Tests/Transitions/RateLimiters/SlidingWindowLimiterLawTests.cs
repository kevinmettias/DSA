using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The sliding-window laws over ISlidingWindowLimiter (program S), run by every arm: seeded streams of request moments at
// several limits and window lengths answer exactly as a list model of the rule - a request is admitted exactly when fewer
// than the limit admissions lie in (now - window, now] - and a time earlier than one already named is refused.
public abstract class SlidingWindowLimiterLawTests<TLimiter>
    where TLimiter : ISlidingWindowLimiter
{
    private const int Streams = 60;
    private const int RequestsPerStream = 300;
    private const int LongestLimit = 6;
    private const int LongestWindow = 9;
    private const int LongestStep = 3;
    private const int Seed = 3620;

    [Fact]
    public void TryAdmit_SeededStreams_AnswerAsTheWindowModel()
    {
        var random = new Random(Seed);

        for (var stream = 0; stream < Streams; stream++)
        {
            var (limit, window) = (random.Next(1, LongestLimit), random.Next(1, LongestWindow));
            AssertStreamAnswersAsModel(Create(limit, window), limit, window, random);
        }
    }

    [Fact]
    public void TryAdmit_AnEarlierTimeThanOneNamed_IsRefused()
    {
        var limiter = Create(2, 3);
        limiter.TryAdmit(5);

        Assert.Throws<ArgumentOutOfRangeException>(() => limiter.TryAdmit(4));
    }

    protected abstract TLimiter Create(int limit, int windowLength);

    private static void AssertStreamAnswersAsModel(TLimiter limiter, int limit, int window, Random random)
    {
        var admitted = new List<int>();
        var now = 0;

        for (var request = 0; request < RequestsPerStream; request++)
        {
            now += random.Next(LongestStep);
            var expected = admitted.Count(moment => moment > now - window) < limit;
            Assert.Equal(expected, limiter.TryAdmit(now));

            if (expected)
            {
                admitted.Add(now);
            }
        }
    }
}
