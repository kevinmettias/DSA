using DSAExperimentation.Operations.Measures;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.Operations.Measures;

public sealed class LimitTheoremsTests
{
    [Fact]
    public void LimitTheorems_SimulatedMeansConverge()
    {
        Assert.True(
            LimitTheorems.BernoulliStandardError(new(0.5), 100) < LimitTheorems.BernoulliStandardError(new(0.5), 10));
        Assert.InRange(LimitTheorems.SimulateBernoulliMean(new(0.3), 10_000), 0.28, 0.32);
        var (mean, variance) = LimitTheorems.SimulateStandardizedBinomial(40, new(0.5), 2000);
        Assert.InRange(mean, -0.12, 0.12);
        Assert.InRange(variance, 0.8, 1.2);
    }

    // Two fair tosses miss one head with chance 1/2, and four miss two heads by one or more with chance 1 - 6/16.
    // Three tosses at 1/4 expect 3/4 of a head: the counts 0, 2 and 3 miss that by at least 3/4.
    [Theory]
    [InlineData(0.5, 2, 0.5, 0.5)]
    [InlineData(0.5, 4, 0.25, 0.625)]
    [InlineData(0.25, 3, 0.25, 37.0 / 64.0)]
    [InlineData(0.5, 4, 0.75, 0.0)]
    public void DeviationProbability_SumsTheTails(double probability, int samples, double margin, double expected) =>
        Assert.Equal(expected, LimitTheorems.DeviationProbability(new UnitInterval(probability), samples, margin), 12);

    [Fact]
    public void LawOfLargeNumbers_LargeMissesBecomeRareAndObeyChebyshev()
    {
        int[] sizes = [10, 100, 1000, 10_000];
        var misses = sizes.Select(size => LimitTheorems.DeviationProbability(new UnitInterval(0.3), size, 0.05)).ToArray();

        Assert.Equal(misses.OrderDescending(), misses);
        Assert.All(sizes.Zip(misses), pair => Assert.True(pair.Second <= 0.3 * 0.7 / (pair.First * 0.05 * 0.05)));
        Assert.InRange(misses[0], 0.7, 1.0);
        Assert.InRange(misses[^1], 0.0, 1e-20);
    }

    // One fair toss: the gap is Φ(1) - 1/2. A hundred: half the chance of exactly fifty heads, C(100,50)/2^100.
    [Fact]
    public void CentralLimitTheorem_TheDistanceToTheNormalLawShrinks()
    {
        Assert.Equal(0.3413447460685429, LimitTheorems.DistanceToNormal(new UnitInterval(0.5), 1), 6);
        Assert.Equal(0.0795892373871788 / 2, LimitTheorems.DistanceToNormal(new UnitInterval(0.5), 100), 6);
        Assert.InRange(LimitTheorems.DistanceToNormal(new UnitInterval(0.2), 10_000), 0.0, 0.01);
        Assert.True(LimitTheorems.DistanceToNormal(new UnitInterval(0.2), 100) > 2 * LimitTheorems.DistanceToNormal(new UnitInterval(0.2), 1000));
    }

    // Two dice miss 7 by 4 or more at 2, 3, 11 and 12, which come from 1 + 2 + 2 + 1 of the 36 throws, and hit it with 6 of them.
    [Fact]
    public void DeviationProbability_OfTwoDice_CountsTheThrows()
    {
        double[] die = [0, .. Enumerable.Repeat(1.0 / 6, 6)];

        Assert.Equal(6.0 / 36, LimitTheorems.DeviationProbability(die, 2, 2), 1e-15);
        Assert.Equal(30.0 / 36, LimitTheorems.DeviationProbability(die, 2, 0.5), 1e-15);
        Assert.Equal(LimitTheorems.DeviationProbability(new UnitInterval(0.3), 50, 0.1), LimitTheorems.DeviationProbability([0.7, 0.3], 50, 0.1), 1e-14);
        Assert.Equal(LimitTheorems.DistanceToNormal(new UnitInterval(0.3), 50), LimitTheorems.DistanceToNormal([0.7, 0.3], 50), 1e-14);
    }

    // Laws that lean to one side, with gaps and with two far humps. The misses stay below Chebyshev's bound and the distance to the
    // normal law below that of Berry and Esseen, and both bounds go to zero.
    [Fact]
    public void Limits_OfSumsOfAnyDraws_KeepToTheirBounds()
    {
        double[][] laws = [[0.9, 0.05, 0, 0.05], [0.5, 0, 0, 0, 0, 0.5], [0.98, 0, 0, 0, 0, 0, 0, 0.02], [0.1, 0.2, 0.3, 0.4]];

        foreach (var law in laws)
        {
            foreach (var samples in (int[])[1, 2, 5, 40, 300])
            {
                foreach (var margin in (double[])[0.05, 0.3, 1])
                {
                    Assert.True(LimitTheorems.DeviationProbability(law, samples, margin) <= LimitTheorems.ChebyshevBound(law, samples, margin) + 1e-12);
                }

                Assert.True(LimitTheorems.DistanceToNormal(law, samples) <= LimitTheorems.BerryEsseenBound(law, samples));
            }

            Assert.Equal(0.1 * LimitTheorems.BerryEsseenBound(law, 1), LimitTheorems.BerryEsseenBound(law, 100), 1e-14);
            Assert.InRange(LimitTheorems.DistanceToNormal(law, 1000), 0, 0.11);
        }
    }

    [Fact]
    public void Limits_RefuseWhatIsNoLawOrNeverVaries()
    {
        Assert.Throws<ArgumentException>(() => LimitTheorems.DistanceToNormal([0, 1], 5));
        Assert.Throws<ArgumentException>(() => LimitTheorems.DeviationProbability([0.5, 0.4], 5, 0.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => LimitTheorems.DeviationProbability([0.5, 0.5], 0, 0.1));
        Assert.Equal(0, LimitTheorems.DeviationProbability([0, 1], 5, 0.1));
    }
}
