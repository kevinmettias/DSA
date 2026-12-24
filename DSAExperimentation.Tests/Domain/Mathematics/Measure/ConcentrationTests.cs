using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ConcentrationTests
{
    private const int LongestSample = 40;

    // Two outcomes make both inequalities equalities: X is 4 with chance 1/4 and else 0, or X is 2 either way of its mean.
    [Fact]
    public void MarkovAndChebyshev_AreReachedByTwoPointLaws()
    {
        Assert.Equal(0.25, Concentration.Markov(1.0, 4.0), 12);
        Assert.Equal(1.0, Concentration.Chebyshev(4.0, 2.0), 12);
        Assert.Equal(0.25, Concentration.Chebyshev(1.0, 2.0), 12);
    }

    // Computed with exact fractions. The third is (3/4)^10, since D(1/2 || 1/4) is ln(4/3)/2.
    [Theory]
    [InlineData(10, 0.5, 0.1, 0.8176220133798439)]
    [InlineData(100, 0.5, 0.1, 0.1335136772513166)]
    [InlineData(20, 0.25, 0.25, 0.056313514709472656)]
    [InlineData(50, 0.1, 0.2, 0.0004605084558150032)]
    public void ChernoffBernoulli_HasItsKnownValues(int samples, double probability, double deviation, double expected) =>
        Assert.Equal(expected, Concentration.ChernoffBernoulli(samples, probability, deviation), 12);

    // 2 e^-2 for a range of one; a range of two needs four times the samples for the same bound.
    [Fact]
    public void Hoeffding_HasItsKnownValues()
    {
        Assert.Equal(0.27067056647322535, Concentration.Hoeffding(100, 1.0, 0.1), 12);
        Assert.Equal(0.27067056647322535, Concentration.Hoeffding(400, 2.0, 0.1), 12);
        Assert.Equal(1.0, Concentration.Hoeffding(10, 1.0, 0.1), 12);
    }

    // Every success probability k/8 and every sample mean above it, for up to forty trials.
    [Fact]
    public void EveryBound_IsAboveTheExactBinomialTail()
    {
        var compared = 0;

        for (var eighths = 1; eighths < 8; eighths++)
        {
            var probability = eighths / 8.0;

            for (var samples = 1; samples <= LongestSample; samples++)
            {
                var weights = BinomialWeights(samples, eighths);

                for (var successes = 1; successes < samples; successes++)
                {
                    // Whole numbers decide whether the sample mean is above the probability.
                    if (8 * successes <= eighths * samples)
                    {
                        continue;
                    }

                    var mean = (double)successes / samples;
                    var deviation = mean - probability;
                    var above = Share(weights, count => count >= successes);
                    var eitherSide = Share(weights, count =>
                        Math.Abs((8 * count) - (eighths * samples)) >= (8 * successes) - (eighths * samples));

                    Assert.InRange(above, 0.0, Concentration.ChernoffBernoulli(samples, probability, deviation));
                    Assert.InRange(above, 0.0, Concentration.Markov(probability, mean));
                    Assert.InRange(eitherSide, 0.0, Concentration.Hoeffding(samples, 1.0, deviation));
                    Assert.InRange(
                        eitherSide, 0.0, Concentration.Chebyshev(probability * (1.0 - probability) / samples, deviation));
                    compared++;
                }
            }
        }

        Assert.Equal(2700, compared);
    }

    // The chance of each number of successes times 8^samples, a whole number.
    private static BigInteger[] BinomialWeights(int samples, int eighths)
    {
        BigInteger[] weights = [BigInteger.One];

        for (var trial = 0; trial < samples; trial++)
        {
            var next = new BigInteger[weights.Length + 1];

            for (var successes = 0; successes < weights.Length; successes++)
            {
                next[successes] += weights[successes] * (8 - eighths);
                next[successes + 1] += weights[successes] * eighths;
            }

            weights = next;
        }

        return weights;
    }

    private static double Share(BigInteger[] weights, Func<int, bool> isCounted)
    {
        var (counted, total) = (BigInteger.Zero, BigInteger.Zero);

        for (var successes = 0; successes < weights.Length; successes++)
        {
            total += weights[successes];
            counted += isCounted(successes) ? weights[successes] : BigInteger.Zero;
        }

        return (double)counted / (double)total;
    }
}
