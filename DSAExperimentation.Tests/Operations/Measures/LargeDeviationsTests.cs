using DSAExperimentation.Operations.Measures;

namespace DSAExperimentation.Tests.Operations.Measures;

public sealed class LargeDeviationsTests
{
    [Fact]
    public void CramerLegendreRate_MatchesBernoulliRateFunction()
    {
        var legendre = LargeDeviations.LegendreRate(new(0.3), new(0.5));
        var closedForm = LargeDeviations.RateFunction(new(0.3), new(0.5));
        Assert.Equal(closedForm, legendre, 3);
        Assert.True(closedForm > 0);
    }

    // The best tilt lies between the points of any fixed grid, or beyond its end.
    [Theory]
    [InlineData(0.505, 0.5)]
    [InlineData(0.102, 0.1)]
    [InlineData(0.5, 1e-14)]
    [InlineData(0.5, 1e-300)]
    [InlineData(0.999999, 0.001)]
    public void LegendreRate_FindsTheBestTilt(double mean, double probability)
    {
        var expected = (mean * Math.Log(mean / probability)) + ((1 - mean) * Math.Log((1 - mean) / (1 - probability)));

        Assert.Equal(1.0, LargeDeviations.LegendreRate(new(mean), new(probability)) / expected, 9);
    }

    [Fact]
    public void LogMomentGenerator_StaysFiniteForALargeTilt() =>
        Assert.Equal(800 - Math.Log(2), LargeDeviations.LogMomentGenerator(800, new(0.5)), 9);

    // The theorem itself, on the exact chances that n dice show 4.5 or more on average: they are never above exp(−nI), and the
    // rate that they fall at comes as close to I as log(n)/n.
    [Fact]
    public void Rate_IsHowFastTheExactChancesOfAnAverageFall()
    {
        (double Value, double Probability)[] die = [.. Enumerable.Range(1, 6).Select(face => ((double)face, 1.0 / 6))];
        var rate = LargeDeviations.Rate(die, 4.5);
        double[] sums = [1];

        for (var dice = 1; dice <= 400; dice++)
        {
            sums = [.. Enumerable.Range(0, (6 * dice) + 1).Select(sum => Enumerable.Range(1, 6)
                .Where(face => sum - face >= 0 && sum - face < sums.Length).Sum(face => sums[sum - face]) / 6)];

            var observed = -Math.Log(sums.Skip((int)Math.Ceiling(4.5 * dice)).Sum()) / dice;
            Assert.True(observed >= rate - 1e-12);
            Assert.True(dice < 10 || observed - rate < Math.Log(dice) / dice);
        }

        Assert.Equal(0, LargeDeviations.Rate(die, 3.5), 12);
        Assert.Equal(LargeDeviations.RateFunction(new(0.3), new(0.5)), LargeDeviations.Rate([(0, 0.5), (1, 0.5)], 0.3), 12);
        Assert.Throws<ArgumentException>(() => LargeDeviations.Rate(die, 7));
    }
}
