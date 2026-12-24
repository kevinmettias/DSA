using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ExpectedUtilityTests
{
    private static readonly double[] Utilities = [0, 1, 5];

    // Every lottery over three outcomes whose probabilities are multiples of one eighth, so the sums are exact.
    private static readonly double[][] Lotteries =
    [
        .. from first in Enumerable.Range(0, 9)
           from second in Enumerable.Range(0, 9 - first)
           select new[] { first / 8.0, second / 8.0, (8 - first - second) / 8.0 },
    ];

    [Fact]
    public void ExpectedUtility_AveragesALottery()
    {
        Assert.Equal(4.0, ExpectedUtility.Value([2.0, 6.0], [0.5, 0.5]), 12);
        Assert.Equal(5.0, ExpectedUtility.Value([2.0, 6.0], [0.25, 0.75]), 12);
    }

    [Fact]
    public void RankingByExpectedUtility_SatisfiesIndependence() =>
        Assert.True(ExpectedUtility.SatisfiesIndependence(
            (first, second) => ExpectedUtility.Value(Utilities, first) >= ExpectedUtility.Value(Utilities, second),
            Lotteries,
            0.25));

    // Allais: a sure outcome gets a bonus. The sure 1 then beats a 7/8 chance of 5, but a quarter chance of the
    // first does not beat a quarter chance of the second.
    [Fact]
    public void ABonusForCertainty_ViolatesIndependence()
    {
        double[] sure = [0, 1, 0];
        double[] risky = [0.125, 0, 0.875];
        double[] nothing = [1, 0, 0];

        Assert.True(Prefers(sure, risky));
        Assert.False(ExpectedUtility.SatisfiesIndependence(Prefers, [sure, risky, nothing], 0.25));

        static bool Prefers(IReadOnlyList<double> first, IReadOnlyList<double> second) => Worth(first) >= Worth(second);

        static double Worth(IReadOnlyList<double> lottery) =>
            ExpectedUtility.Value(Utilities, lottery) + (lottery.Contains(1.0) ? 4.0 : 0.0);
    }
}
