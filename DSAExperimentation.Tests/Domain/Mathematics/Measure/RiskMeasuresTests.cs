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

    // VaR at confidence c is the smallest loss l with P(L > l) <= 1 - c (McNeil, Frey and Embrechts,
    // Quantitative Risk Management). The brute force compares those counts in whole percents.
    [Fact]
    public void ValueAtRisk_MatchesItsDefinitionAtEveryWholePercent()
    {
        for (var count = 1; count <= 200; count++)
        {
            var returns = Enumerable.Range(0, count).Select(value => (double)value).ToArray();
            for (var percent = 1; percent < 100; percent++)
            {
                var expected = returns.Last(value =>
                    returns.Count(other => other < value) * 100 <= (100 - percent) * count);

                Assert.Equal(expected, RiskMeasures.ValueAtRisk(returns, percent / 100.0));
            }
        }
    }

    [Fact]
    public void ValueAtRisk_AllowsOneWorseReturnWhenTheTailHoldsOneObservation()
    {
        double[] ten = [.. Enumerable.Range(1, 10).Select(value => -value / 100.0)];
        double[] twenty = [.. Enumerable.Range(1, 20).Select(value => -value / 100.0)];

        Assert.Equal(-0.09, RiskMeasures.ValueAtRisk(ten, 0.9), 12);
        Assert.Equal(-0.19, RiskMeasures.ValueAtRisk(twenty, 0.95), 12);
        Assert.Equal(-0.095, RiskMeasures.ConditionalValueAtRisk(ten, 0.9), 12);
    }
}
