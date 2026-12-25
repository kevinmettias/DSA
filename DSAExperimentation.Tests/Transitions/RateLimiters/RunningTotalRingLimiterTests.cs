using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The running-total ring's own edges: a request at the limit is refused, a jump past a whole window clears every slot
// and the total with it, and a window of zero is refused. The law suite holds the rest, backward time included.
public sealed partial class RunningTotalRingLimiterTests
{
    [Fact]
    public void TryAdmit_AtTheLimit_IsRefused()
    {
        var limiter = new RunningTotalRingLimiter(2, 4);
        limiter.TryAdmit(1);
        limiter.TryAdmit(2);

        Assert.False(limiter.TryAdmit(3));
    }

    [Fact]
    public void TryAdmit_AfterAJumpPastAWindow_AdmitsAFullLimitAgain()
    {
        var limiter = new RunningTotalRingLimiter(2, 4);
        limiter.TryAdmit(1);
        limiter.TryAdmit(1);

        Assert.Equal((true, true, false), (limiter.TryAdmit(100), limiter.TryAdmit(100), limiter.TryAdmit(101)));
    }

    [Fact]
    public void Constructor_AWindowOfZero_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => new RunningTotalRingLimiter(1, 0));
}
