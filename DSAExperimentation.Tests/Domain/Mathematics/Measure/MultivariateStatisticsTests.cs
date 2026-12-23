using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class MultivariateStatisticsTests
{
    [Fact]
    public void MultivariateStatistics_ComputeCovarianceOlsAndLeadingComponent()
    {
        var covariance = MultivariateStatistics.Covariance([[1, 1], [2, 2], [3, 3]]);
        Assert.Equal(1, covariance[0, 0], 12);
        Assert.Equal(1, covariance[0, 1], 12);

        var coefficients = MultivariateStatistics.OlsWithIntercept(
            [[1, 0], [0, 1], [1, 1], [2, 1]],
            [6, 7, 9, 11]);
        Assert.Equal(4, coefficients[0], 9);
        Assert.Equal(2, coefficients[1], 9);
        Assert.Equal(3, coefficients[2], 9);

        var component = MultivariateStatistics.FirstPrincipalComponent(new double[,] { { 4, 0 }, { 0, 1 } });
        Assert.Equal(1, Math.Abs(component[0]), 12);
        Assert.Equal(0, component[1], 12);
    }
}
