using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// GCRA's own edges: a burst is admitted at one moment and the next event refused until an interval passes, and a burst
// or an interval below 1 is refused. TokenBucketLimiterLaws holds it to the bucket's answers.
public sealed partial class GcraLimiterTests
{
    [Fact]
    public void TryAdmit_ABurstAtOneMoment_IsAdmittedAndTheNextRefusedUntilAnIntervalPasses()
    {
        var limiter = new GcraLimiter(2, 5);

        Assert.Equal([true, true, false, true], new[] { 0, 0, 4, 5 }.Select(limiter.TryAdmit).ToArray());
    }

    [Fact]
    public void Constructor_ABurstBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new GcraLimiter(0, 5));

    [Fact]
    public void Constructor_AnIntervalBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new GcraLimiter(2, 0));
}
