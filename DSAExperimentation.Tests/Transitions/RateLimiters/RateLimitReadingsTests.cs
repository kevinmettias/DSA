using DSAExperimentation.Transitions.RateLimiters;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// Two requests a window of three moments: the third at a moment is refused, and an admission leaves exactly one window
// after it.
public sealed partial class RateLimitReadingsTests
{
    [Fact]
    public void AdmittedOf_ABurstThenALaterRequest_RefusesTheThirdAndAdmitsAfterTheWindow() =>
        Assert.Equal([true, true, false, false, true], RateLimitReadings.AdmittedOf(new SlidingWindowLimiter(2, 3), [0, 0, 0, 2, 3]));
}
