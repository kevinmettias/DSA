using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Tests.Mechanisms.Timed;

// The shared expiry rule: a life's end is its start plus its length, and one that would pass int.MaxValue ends there.
public sealed partial class ExpiryTimesTests
{
    [Fact]
    public void After_InsideTheIntRange_IsTheStartPlusTheLength() => Assert.Equal(12, ExpiryTimes.After(8, 4));

    [Fact]
    public void After_PastTheEndOfTheIntRange_SaturatesAtIntMaxValue() =>
        Assert.Equal(int.MaxValue, ExpiryTimes.After(int.MaxValue - 1, 4));
}
