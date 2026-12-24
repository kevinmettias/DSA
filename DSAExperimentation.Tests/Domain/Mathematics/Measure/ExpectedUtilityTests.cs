using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ExpectedUtilityTests
{
    private static readonly Rational[] Utilities = [0, 1, 5];

    // Every lottery over three outcomes whose probabilities are multiples of one eighth.
    private static readonly Rational[][] Lotteries =
    [
        .. from first in Enumerable.Range(0, 9)
           from second in Enumerable.Range(0, 9 - first)
           select new Rational[] { new(first, 8), new(second, 8), new(8 - first - second, 8) },
    ];

    [Fact]
    public void ExpectedUtility_AveragesALottery()
    {
        Assert.Equal(4.0, ExpectedUtility.Value([2.0, 6.0], [0.5, 0.5]), 12);
        Assert.Equal(5.0, ExpectedUtility.Value([2.0, 6.0], [0.25, 0.75]), 12);
        Assert.Equal(new Rational(11, 8), ExpectedUtility.Value(Utilities, [new(5, 8), new(1, 8), new(2, 8)]));
    }

    [Fact]
    public void RankingByExpectedUtility_SatisfiesIndependence() =>
        Assert.True(ExpectedUtility.SatisfiesIndependence(
            (first, second) => ExpectedUtility.Value(Utilities, first) >= ExpectedUtility.Value(Utilities, second),
            Lotteries,
            new(1, 4)));

    // With equally spaced utilities many lotteries tie, and 3/10 has no exact binary form. A tie must survive the mixing.
    [Fact]
    public void LotteriesThatAreEquallyGood_StaySoInAMixture()
    {
        Rational[] spaced = [0, 1, 2];

        Assert.True(ExpectedUtility.SatisfiesIndependence(
            (first, second) => ExpectedUtility.Value(spaced, first) >= ExpectedUtility.Value(spaced, second),
            Lotteries,
            new(3, 10)));
    }

    // Allais: a sure outcome gets a bonus. The sure 1 then beats a 7/8 chance of 5, but a quarter chance of the
    // first does not beat a quarter chance of the second.
    [Fact]
    public void ABonusForCertainty_ViolatesIndependence()
    {
        Rational[] sure = [0, 1, 0];
        Rational[] risky = [new(1, 8), 0, new(7, 8)];
        Rational[] nothing = [1, 0, 0];

        Assert.True(Prefers(sure, risky));
        Assert.False(ExpectedUtility.SatisfiesIndependence(Prefers, [sure, risky, nothing], new(1, 4)));

        static bool Prefers(IReadOnlyList<Rational> first, IReadOnlyList<Rational> second) => Worth(first) >= Worth(second);

        static Rational Worth(IReadOnlyList<Rational> lottery) =>
            ExpectedUtility.Value(Utilities, lottery) + (lottery.Contains(Rational.One) ? 4 : 0);
    }
}
