using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The review's rate limiter, the token-bucket configuration: a burst admitted at once, then a refill
// rate; the sliding window's exact-expiry behavior is the contrasting configuration.
public sealed partial class TokenBucketLimiterTests
{
    [Fact]
    public void TryAdmit_AdmitsTheBurstThenRefusesUntilATokenRefills()
    {
        var limiter = new TokenBucketLimiter(burst: 2, unitsPerToken: 3);

        Assert.True(limiter.TryAdmit(0));
        Assert.True(limiter.TryAdmit(0));
        Assert.False(limiter.TryAdmit(2));
        Assert.True(limiter.TryAdmit(3));
        Assert.False(limiter.TryAdmit(5));
        Assert.True(limiter.TryAdmit(6));
    }

    [Fact]
    public void TryAdmit_LargeJump_RefillsOnlyToTheBurst()
    {
        var limiter = new TokenBucketLimiter(burst: 2, unitsPerToken: 3);
        limiter.TryAdmit(0);
        limiter.TryAdmit(0);

        Assert.True(limiter.TryAdmit(1_000));
        Assert.True(limiter.TryAdmit(1_000));
        Assert.False(limiter.TryAdmit(1_000));
    }

    [Fact]
    public void TryAdmit_PollingFasterThanTheRefill_KeepsTheFractionalProgress()
    {
        var limiter = new TokenBucketLimiter(burst: 1, unitsPerToken: 3);
        limiter.TryAdmit(0);

        Assert.False(limiter.TryAdmit(1));
        Assert.False(limiter.TryAdmit(2));
        Assert.True(limiter.TryAdmit(3));
    }

    [Fact]
    public void AdmittingAcrossTheIntExtremes_RefillsToTheBurst()
    {
        var limiter = new TokenBucketLimiter(burst: 2, unitsPerToken: 3);

        Assert.True(limiter.TryAdmit(int.MinValue));
        Assert.True(limiter.TryAdmit(int.MinValue));
        Assert.True(limiter.TryAdmit(int.MaxValue));
        Assert.True(limiter.TryAdmit(int.MaxValue));
        Assert.False(limiter.TryAdmit(int.MaxValue));
    }

    [Fact]
    public void TimeRunningBackwards_Throws()
    {
        var limiter = new TokenBucketLimiter(burst: 1, unitsPerToken: 2);
        limiter.TryAdmit(5);

        Assert.Throws<ArgumentOutOfRangeException>(() => limiter.TryAdmit(4));
    }

    [Fact]
    public void Constructor_NonPositiveConfiguration_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TokenBucketLimiter(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TokenBucketLimiter(1, 0));
    }
}
