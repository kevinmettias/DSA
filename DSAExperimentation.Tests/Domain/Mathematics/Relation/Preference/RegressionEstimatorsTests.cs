using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class RegressionEstimatorsTests
{
    [Fact]
    public void RegressionEstimators_ComputeOlsStationaryMeanAndElasticity()
    {
        var (slope, intercept) = RegressionEstimators.Ols([1, 2, 3], [2, 4, 6]);
        Assert.Equal(2, slope, 12);
        Assert.Equal(0, intercept, 12);
        Assert.Equal(4, RegressionEstimators.AutoregressiveSteadyState(2, 0.5), 12);
        Assert.Equal(-1, RegressionEstimators.Elasticity(1, 0.5, 1, 2), 12);
    }
}
