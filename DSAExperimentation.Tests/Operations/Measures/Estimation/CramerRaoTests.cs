using DSAExperimentation.Operations.Measures.Estimation;
using DSAExperimentation.Relations.Orders.Preferences;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class CramerRaoTests
{
    // The number of heads in n tosses has information n/(p(1-p)) about p, and its share of n has variance p(1-p)/n, which is
    // the least.
    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(5, 1, 3)]
    [InlineData(8, 4, 5)]
    public void LeastVariance_OfTheShareOfHeads_IsReached(int tosses, int numerator, int denominator)
    {
        var chance = new Rational(numerator, denominator);
        var (chances, slope) = Heads(tosses, chance);
        Rational[] share = [.. Enumerable.Range(0, tosses + 1).Select(heads => new Rational(heads, tosses))];

        var information = CramerRao.FisherInformation(chances, [slope]);

        Assert.Equal(tosses / (chance * (1 - chance)), information[0][0]);
        Assert.Equal([Rational.One], CramerRao.GradientOfMean([slope], share));
        Assert.Equal(chance * (1 - chance) / tosses, CramerRao.LeastVariance(information, [1]));
        Assert.Equal(Variance(chances, share), CramerRao.LeastVariance(information, [1]));
    }

    // For random families with one to three parameters, and any statistic. The bound is reached exactly when the statistic is a
    // combination of the scores and a constant, as the second one is.
    [Fact]
    public void Variance_OfAnyStatistic_IsNotBelowTheBound()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            var (outcomes, parameters) = (random.Next(2, 7), random.Next(1, 4));
            int[] weights = [.. Enumerable.Range(0, outcomes).Select(_ => random.Next(1, 6))];
            Rational[] chances = [.. weights.Select(weight => new Rational(weight, weights.Sum()))];
            Rational[][] slopes = [.. Enumerable.Range(0, parameters).Select(_ => Slope(outcomes))];
            Rational[] factors = [.. slopes.Select(_ => new Rational(random.Next(-3, 4), 2))];
            Rational[] any = [.. chances.Select(_ => new Rational(random.Next(-9, 10), 3))];
            Rational[] scores =
            [
                .. chances.Select((chance, outcome) =>
                    slopes.Zip(factors, (slope, factor) => factor * slope[outcome] / chance).Aggregate((Rational)7, Rational.Combine)),
            ];

            Assert.True(Variance(chances, any) >= Bound(any));
            Assert.Equal(Variance(chances, scores), Bound(scores));

            Rational Bound(Rational[] statistic) => Assert.NotNull(CramerRao.LeastVariance(
                CramerRao.FisherInformation(chances, slopes), CramerRao.GradientOfMean(slopes, statistic)));
        }

        Rational[] Slope(int outcomes)
        {
            Rational[] free = [.. Enumerable.Range(1, outcomes - 1).Select(_ => new Rational(random.Next(-4, 5), 5))];

            return [.. free, -free.Aggregate(Rational.Identity, Rational.Combine)];
        }
    }

    // Two parameters that enter only through their sum: the sum can be estimated, and each of them cannot.
    [Fact]
    public void LeastVariance_OfWhatTheLawDoesNotShow_DoesNotExist()
    {
        var information = CramerRao.FisherInformation([new(1, 4), new(3, 4)], [[1, -1], [1, -1]]);

        Assert.Equal(new Rational(3, 16), CramerRao.LeastVariance(information, [1, 1]));
        Assert.Null(CramerRao.LeastVariance(information, [1, 0]));
    }

    [Fact]
    public void FisherInformation_RefusesWhatIsNoFamily()
    {
        Assert.Throws<ArgumentException>(() => CramerRao.FisherInformation([1, 1], []));
        Assert.Throws<ArgumentException>(() => CramerRao.FisherInformation([1, 0], [[-1, 1]]));
        Assert.Throws<ArgumentException>(() => CramerRao.FisherInformation([new(1, 2), new(1, 2)], [[1, 1]]));
        Assert.Throws<ArgumentException>(() => CramerRao.FisherInformation([new(1, 2), new(1, 2)], [[0]]));
    }

    private static (Rational[] Chances, Rational[] Slope) Heads(int tosses, Rational chance)
    {
        var chances = new Rational[tosses + 1];
        var slope = new Rational[tosses + 1];
        chances[0] = 1;

        // One more toss: k heads come from k before and a tail, or k - 1 before and a head. The slopes follow by the product rule.
        for (var toss = 1; toss <= tosses; toss++)
        {
            for (var heads = toss; heads >= 0; heads--)
            {
                var (fewer, slopeOfFewer) = heads == 0 ? (default, default) : (chances[heads - 1], slope[heads - 1]);
                slope[heads] = (slope[heads] * (1 - chance)) - chances[heads] + (slopeOfFewer * chance) + fewer;
                chances[heads] = (chances[heads] * (1 - chance)) + (fewer * chance);
            }
        }

        return (chances, slope);
    }

    private static Rational Variance(Rational[] chances, Rational[] statistic)
    {
        var mean = ExpectedUtility.Value(statistic, chances);

        return ExpectedUtility.Value([.. statistic.Select(value => (value - mean) * (value - mean))], chances);
    }
}
