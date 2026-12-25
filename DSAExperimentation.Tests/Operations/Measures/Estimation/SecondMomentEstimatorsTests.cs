using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class SecondMomentEstimatorsTests
{
    [Fact]
    public void SecondMomentEstimators_ComputeCovarianceOlsAndLeadingComponent()
    {
        var covariance = SecondMomentEstimators.Covariance([[1, 1], [2, 2], [3, 3]]);
        Assert.Equal(1, covariance[0, 0], 12);
        Assert.Equal(1, covariance[0, 1], 12);

        var coefficients = SecondMomentEstimators.OlsWithIntercept(
            [[1, 0], [0, 1], [1, 1], [2, 1]],
            [6, 7, 9, 11]);
        Assert.Equal(4, coefficients[0], 9);
        Assert.Equal(2, coefficients[1], 9);
        Assert.Equal(3, coefficients[2], 9);

        var component = SecondMomentEstimators.FirstPrincipalComponent(new double[,] { { 4, 0 }, { 0, 1 } });
        Assert.Equal(1, Math.Abs(component[0]), 12);
        Assert.Equal(0, component[1], 12);
    }

    // The direction of the largest spread does not depend on the unit of the measurements.
    [Theory]
    [InlineData(1.0)]
    [InlineData(1e-12)]
    [InlineData(1e-100)]
    public void FirstPrincipalComponent_DoesNotDependOnTheUnit(double unit)
    {
        var component = SecondMomentEstimators.FirstPrincipalComponent(
            new[,] { { unit, 0.9 * unit }, { 0.9 * unit, unit } });

        Assert.Equal(Math.Sqrt(0.5), component[0], 9);
        Assert.Equal(Math.Sqrt(0.5), component[1], 9);
    }

    // Time stamps in seconds: the squares of the predictor hide its spread unless its mean is taken off first.
    [Fact]
    public void OlsWithIntercept_FitsPredictorsFarFromZero()
    {
        const double Start = 1.7e9;
        double[][] features = [.. Enumerable.Range(0, 10).Select(index => new[] { Start + index })];
        double[] responses = [.. Enumerable.Range(0, 10).Select(index => (2.0 * index) + 1.0)];

        var coefficients = SecondMomentEstimators.OlsWithIntercept(features, responses);

        Assert.Equal(2.0, coefficients[1], 9);
        Assert.Equal(1.0, coefficients[0] + (coefficients[1] * Start), 4);
    }

    [Fact]
    public void OlsWithIntercept_WithAConstantPredictor_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() =>
            SecondMomentEstimators.OlsWithIntercept([[0.1], [0.1], [0.1]], [1.0, 2.0, 3.0]));
}
