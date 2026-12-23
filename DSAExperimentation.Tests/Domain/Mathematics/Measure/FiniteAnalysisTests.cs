using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class FiniteAnalysisTests
{
    [Fact]
    public void FiniteAnalysis_HoldsCauchySchwarzAndContractionIteration()
    {
        double[] x = [1, 2, 3];
        double[] y = [4, -1, 2];
        Assert.Equal(8, FiniteAnalysis.InnerProduct(x, y), 12);
        Assert.Equal(Math.Sqrt(14), FiniteAnalysis.L2Norm(x), 12);
        Assert.True(FiniteAnalysis.SatisfiesCauchySchwarz(x, y));
        Assert.False(FiniteAnalysis.SatisfiesCauchySchwarz([2, 0], [3, 0], tolerance: -0.5));

        var iterates = FiniteAnalysis.Iterate(value => (value + 2) / 2, 0, 10);
        Assert.InRange(iterates[^1], 1.99, 2.0);
        Assert.True(iterates[5] > iterates[1]);
    }
}
