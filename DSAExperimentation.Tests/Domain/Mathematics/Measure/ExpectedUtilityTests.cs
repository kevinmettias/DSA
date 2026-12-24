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

    // The utilities are hidden behind the preference. What is found is the same up to where 0 and 1 are put, so it ranks every
    // two lotteries alike.
    [Fact]
    public void UtilitiesOf_APreferenceWithHiddenUtilities_FindsThem()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 100; round++)
        {
            Rational[] hidden = [.. Enumerable.Range(0, 3).Select(_ => new Rational(random.Next(-20, 21), random.Next(1, 5)))];
            var (least, most) = (hidden.Min(), hidden.Max());

            var found = ExpectedUtility.UtilitiesOf(Prefers, 3, 100_000);

            Assert.Equal(hidden.Select(utility => least == most ? 0 : (utility - least) / (most - least)), found);
            Assert.All(Lotteries.Zip(Lotteries.Skip(1)), pair => Assert.Equal(
                Prefers(pair.First, pair.Second),
                ExpectedUtility.Value(found, pair.First) >= ExpectedUtility.Value(found, pair.Second)));

            bool Prefers(IReadOnlyList<Rational> first, IReadOnlyList<Rational> second) =>
                ExpectedUtility.Value(hidden, first) >= ExpectedUtility.Value(hidden, second);
        }
    }

    // Someone who looks only at the worst that can happen finds no gamble on it as good as the middle outcome: continuity fails.
    [Fact]
    public void UtilitiesOf_APreferenceForTheBestWorstCase_DoNotExist()
    {
        Assert.Throws<ArgumentException>(() => ExpectedUtility.UtilitiesOf((first, second) => Worst(first) >= Worst(second), 3, 1000));

        static int Worst(IReadOnlyList<Rational> lottery) => lottery.Index().First(outcome => outcome.Item.Sign > 0).Index;
    }

    // The bonus for certainty again. The utilities that the gambles give do not rank the other lotteries, so there are none.
    [Fact]
    public void UtilitiesOf_APreferenceThatIsNotIndependent_DoNotRankAllLotteries()
    {
        var found = ExpectedUtility.UtilitiesOf(Prefers, 3, 1000);

        Assert.Contains(
            Lotteries.SelectMany(first => Lotteries.Select(second => (first, second))),
            pair => Prefers(pair.first, pair.second) != (ExpectedUtility.Value(found, pair.first) >= ExpectedUtility.Value(found, pair.second)));

        static bool Prefers(IReadOnlyList<Rational> first, IReadOnlyList<Rational> second) => Worth(first) >= Worth(second);

        static Rational Worth(IReadOnlyList<Rational> lottery) =>
            ExpectedUtility.Value(Utilities, lottery) + (lottery.Contains(Rational.One) ? 2 : 0);
    }
}
