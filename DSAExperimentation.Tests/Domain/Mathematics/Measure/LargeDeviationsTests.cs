using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class LargeDeviationsTests
{
    [Fact]
    public void CramerLegendreRate_MatchesBernoulliRateFunction()
    {
        var legendre = LargeDeviations.LegendreRate(0.3, 0.5);
        var closedForm = LargeDeviations.RateFunction(0.3, 0.5);
        Assert.Equal(closedForm, legendre, 3);
        Assert.True(closedForm > 0);
    }
}
