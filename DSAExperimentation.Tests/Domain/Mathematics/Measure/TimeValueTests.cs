using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class TimeValueTests
{
    [Fact]
    public void TimeValue_DiscountsAndCompounds()
    {
        Assert.Equal(100.0, TimeValue.PresentValue(110.0, 0.1, 1), 12);
        Assert.Equal(110.0, TimeValue.FutureValue(100.0, 0.1, 1), 12);
        Assert.True(TimeValue.AnnuityPresentValue(10.0, 0.1, 3) > 24.0);
    }
}
