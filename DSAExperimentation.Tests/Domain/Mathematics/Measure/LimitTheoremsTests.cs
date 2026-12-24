using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class LimitTheoremsTests
{
    [Fact]
    public void LimitTheorems_SimulatedMeansConverge()
    {
        Assert.True(
            LimitTheorems.BernoulliStandardError(0.5, 100) < LimitTheorems.BernoulliStandardError(0.5, 10));
        Assert.InRange(LimitTheorems.SimulateBernoulliMean(0.3, 10_000), 0.28, 0.32);
        var (mean, variance) = LimitTheorems.SimulateStandardizedBinomial(40, 0.5, 2000);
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
        Assert.Equal(expected, LimitTheorems.DeviationProbability(probability, samples, margin), 12);

    [Fact]
    public void LawOfLargeNumbers_LargeMissesBecomeRareAndObeyChebyshev()
    {
        int[] sizes = [10, 100, 1000, 10_000];
        var misses = sizes.Select(size => LimitTheorems.DeviationProbability(0.3, size, 0.05)).ToArray();

        Assert.Equal(misses.OrderDescending(), misses);
        Assert.All(sizes.Zip(misses), pair => Assert.True(pair.Second <= 0.3 * 0.7 / (pair.First * 0.05 * 0.05)));
        Assert.InRange(misses[0], 0.7, 1.0);
        Assert.InRange(misses[^1], 0.0, 1e-20);
    }

    // One fair toss: the gap is Φ(1) - 1/2. A hundred: half the chance of exactly fifty heads, C(100,50)/2^100.
    [Fact]
    public void CentralLimitTheorem_TheDistanceToTheNormalLawShrinks()
    {
        Assert.Equal(0.3413447460685429, LimitTheorems.DistanceToNormal(0.5, 1), 6);
        Assert.Equal(0.0795892373871788 / 2, LimitTheorems.DistanceToNormal(0.5, 100), 6);
        Assert.InRange(LimitTheorems.DistanceToNormal(0.2, 10_000), 0.0, 0.01);
        Assert.True(LimitTheorems.DistanceToNormal(0.2, 100) > 2 * LimitTheorems.DistanceToNormal(0.2, 1000));
    }
}
