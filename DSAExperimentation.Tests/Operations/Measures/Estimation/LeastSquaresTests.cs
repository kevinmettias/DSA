using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class LeastSquaresTests
{
    [Fact]
    public void LeastSquares_RecoversTheExactLine()
    {
        var (slope, intercept) = LeastSquares.FitLine([0.0, 1.0, 2.0, 3.0], [1.0, 3.0, 5.0, 7.0]);

        Assert.Equal(2.0, slope, 12);
        Assert.Equal(1.0, intercept, 12);
    }

    // The mean of three times 0.1 is not 0.1 in binary, so the spread around it is tiny but not zero.
    [Fact]
    public void FitLine_WithEqualPredictors_IsRefused() =>
        Assert.Throws<ArgumentException>(() => LeastSquares.FitLine([0.1, 0.1, 0.1], [1.0, 2.0, 3.0]));
}
