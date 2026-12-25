using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The review's rate-limiter configuration: a limit per sliding window, counted at the caller's
// moment. The laws are admission up to the limit, expiry exactly one window later, and no clock read.
public sealed partial class SlidingWindowLimiterTests
{
    [Fact]
    public void TryAdmit_AdmitsUpToTheLimitPerWindow()
    {
        var limiter = new SlidingWindowLimiter(limit: 2, windowLength: 3);

        Assert.True(limiter.TryAdmit(0));
        Assert.True(limiter.TryAdmit(0));
        Assert.False(limiter.TryAdmit(0));
        Assert.Equal(2, limiter.Count(0));
    }

    [Fact]
    public void TryAdmit_ExpiresAnEventExactlyOneWindowLater()
    {
        var limiter = new SlidingWindowLimiter(limit: 2, windowLength: 3);
        limiter.TryAdmit(0);
        limiter.TryAdmit(0);

        Assert.False(limiter.TryAdmit(2));
        Assert.True(limiter.TryAdmit(3));
        Assert.Equal(1, limiter.Count(3));
    }

    [Fact]
    public void TryAdmit_SpreadOverTheWindow_CountsEveryLiveEvent()
    {
        var limiter = new SlidingWindowLimiter(limit: 3, windowLength: 4);
        Assert.True(limiter.TryAdmit(0));
        Assert.True(limiter.TryAdmit(1));
        Assert.True(limiter.TryAdmit(2));
        Assert.False(limiter.TryAdmit(3));
        Assert.Equal(3, limiter.Count(3));
        Assert.True(limiter.TryAdmit(4));
        Assert.Equal(3, limiter.Count(4));
    }

    [Fact]
    public void TimeRunningBackwards_Throws()
    {
        var limiter = new SlidingWindowLimiter(limit: 1, windowLength: 3);
        limiter.TryAdmit(5);

        Assert.Throws<ArgumentOutOfRangeException>(() => limiter.TryAdmit(4));
    }

    [Fact]
    public void TryAdmit_AtTheSmallestMoment_CountsTheAdmission()
    {
        var limiter = new SlidingWindowLimiter(limit: 1, windowLength: 3);

        Assert.True(limiter.TryAdmit(int.MinValue));
        Assert.False(limiter.TryAdmit(int.MinValue));
        Assert.Equal(1, limiter.Count(int.MinValue));
    }

    [Fact]
    public void Constructor_NonPositiveConfiguration_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlidingWindowLimiter(0, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlidingWindowLimiter(1, 0));
    }
}
