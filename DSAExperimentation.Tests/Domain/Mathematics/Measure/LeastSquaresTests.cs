using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class LeastSquaresTests
{
    [Fact]
    public void LeastSquares_RecoversTheExactLine()
    {
        var (slope, intercept) = LeastSquares.FitLine([0.0, 1.0, 2.0, 3.0], [1.0, 3.0, 5.0, 7.0]);

        Assert.Equal(2.0, slope, 12);
        Assert.Equal(1.0, intercept, 12);
    }
}
