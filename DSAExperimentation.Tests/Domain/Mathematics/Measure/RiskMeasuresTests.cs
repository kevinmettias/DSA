using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class RiskMeasuresTests
{
    [Fact]
    public void RiskMeasures_MatchKnownQuantiles()
    {
        double[] returns = [-0.2, -0.1, 0.0, 0.1, 0.2, 0.3];
        Assert.Equal(-0.1, RiskMeasures.ValueAtRisk(returns, 0.8), 12);
        Assert.Equal(-0.15, RiskMeasures.ConditionalValueAtRisk(returns, 0.8), 12);
    }
}
