using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Mechanisms.RateLimiters;

namespace DSAExperimentation.Tests.Mechanisms.RateLimiters;

// The log and the ring enforce one rule with different costs, so the ring is the log's reference: on
// random streams of moments (repeats, gaps longer than the window, the int extremes) the two must make
// every decision alike. The hand cases pin the rule's two edges - admission up to the limit and expiry
// exactly one window later.
public sealed partial class SlidingWindowLogLimiterTests
{
    private const int StreamCount = 200;
    private const int EventsPerStream = 300;
    private const int MaxLimit = 5;
    private const int MaxWindow = 8;
    private const int MaxStep = 4;
    private const int Seed = 2026;

    [Fact]
    public void TryAdmit_AdmitsUpToTheLimitPerWindow()
    {
        var limiter = Create(limit: 2, windowLength: 3);

        Assert.True(limiter.TryAdmit(0));
        Assert.True(limiter.TryAdmit(0));
        Assert.False(limiter.TryAdmit(0));
    }

    [Fact]
    public void TryAdmit_ExpiresAnEventExactlyOneWindowLater()
    {
        var limiter = Create(limit: 2, windowLength: 3);
        limiter.TryAdmit(0);
        limiter.TryAdmit(0);

        Assert.False(limiter.TryAdmit(2));
        Assert.True(limiter.TryAdmit(3));
        Assert.True(limiter.TryAdmit(3));
        Assert.False(limiter.TryAdmit(3));
    }

    [Fact]
    public void TryAdmit_RandomStreams_DecideAsTheRingLimiterDoes()
    {
        var random = new Random(Seed);

        for (var stream = 0; stream < StreamCount; stream++)
        {
            var limit = random.Next(1, MaxLimit + 1);
            var window = random.Next(1, MaxWindow + 1);
            var ring = new SlidingWindowLimiter(limit, window);
            var log = Create(limit, window);
            var now = random.Next(-MaxWindow, MaxWindow);

            for (var step = 0; step < EventsPerStream; step++)
            {
                now += random.Next(0, MaxStep);
                Assert.Equal(ring.TryAdmit(now), log.TryAdmit(now));
            }
        }
    }

    [Fact]
    public void TryAdmit_AtTheIntExtremes_KeepsTheWindowLaw()
    {
        var limiter = Create(limit: 1, windowLength: 2);

        Assert.True(limiter.TryAdmit(int.MinValue));
        Assert.False(limiter.TryAdmit(int.MinValue + 1));
        Assert.True(limiter.TryAdmit(int.MinValue + 2));
        Assert.True(limiter.TryAdmit(int.MaxValue));
        Assert.False(limiter.TryAdmit(int.MaxValue));
    }

    [Fact]
    public void TryAdmit_TimeRunningBackwards_Throws()
    {
        var limiter = Create(limit: 1, windowLength: 2);
        limiter.TryAdmit(5);

        Assert.Throws<ArgumentOutOfRangeException>(() => limiter.TryAdmit(4));
    }

    [Fact]
    public void Constructor_LogAlreadyHoldingMoments_Throws()
    {
        var log = new BoundedQueue<int>(1);
        log.TryEnqueue(0);

        Assert.Throws<ArgumentException>(() => new SlidingWindowLogLimiter<BoundedQueue<int>>(log, windowLength: 1));
    }

    [Fact]
    public void Constructor_WindowBelowOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new SlidingWindowLogLimiter<BoundedQueue<int>>(new BoundedQueue<int>(1), windowLength: 0));

    private static SlidingWindowLogLimiter<BoundedQueue<int>> Create(int limit, int windowLength)
        => new(new BoundedQueue<int>(limit), windowLength);
}
