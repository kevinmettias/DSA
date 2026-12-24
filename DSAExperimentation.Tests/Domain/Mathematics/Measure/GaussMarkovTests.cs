using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class GaussMarkovTests
{
    [Fact]
    public void GaussMarkov_ResidualsAreOrthogonalToDesign()
    {
        double[][] features = [[1, 0], [0, 1], [1, 1], [2, 1]];
        double[] response = [6, 7, 9, 11];
        var residuals = GaussMarkov.Residuals(features, response);
        Assert.Equal(4, residuals.Length);
        Assert.True(GaussMarkov.ResidualsOrthogonalToDesign(features, response));
        Assert.Equal(0.0, residuals.Sum(), 9);
    }

    [Fact]
    public void Residuals_OfAYearlySeries_AreOrthogonalToTheDesign()
    {
        double[][] features = [.. Enumerable.Range(1990, 31).Select(year => new double[] { year })];
        double[] response = [.. Enumerable.Range(0, 31).Select(index => 1e4 + (37.0 * index) + (100 * Math.Sin(index)))];

        Assert.True(GaussMarkov.ResidualsOrthogonalToDesign(features, response));
        Assert.Equal(0.0, GaussMarkov.Residuals(features, response).Sum(), 6);
    }
}
