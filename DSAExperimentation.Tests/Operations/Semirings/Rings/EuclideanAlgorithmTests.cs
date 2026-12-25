using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Values.Numbers.Integers.Words;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings;

public sealed partial class EuclideanAlgorithmTests
{
    [Fact]
    public void GreatestCommonDivisor_UpToItsSign_IsTheOneOfTheFramework()
    {
        for (var first = -60; first <= 60; first++)
        {
            for (var second = -60; second <= 60; second++)
            {
                var expected = BigInteger.GreatestCommonDivisor(first, second);

                Assert.Equal(expected, Math.Abs(EuclideanAlgorithm.GreatestCommonDivisor<CheckedInteger<int>, int>(first, second)));
            }
        }
    }

    // The same procedure over an integer that is not one of C#'s: 2^100 · 3 and 2^90 · 15 share 2^90 · 3.
    [Fact]
    public void GreatestCommonDivisor_RunsOverAnyRingThatDivides()
    {
        var shared = EuclideanAlgorithm.GreatestCommonDivisor<WordInteger<ArrayWords>, WordInteger<ArrayWords>>(
            WordIntegers.Of<ArrayWords>((BigInteger.One << 100) * 3), WordIntegers.Of<ArrayWords>((BigInteger.One << 90) * 15));

        Assert.Equal((BigInteger.One << 90) * 3, WordIntegers.ValueOf(shared));
    }

    // Bezout's identity on every pair up to 60 of either sign, and over the integers from words.
    [Fact]
    public void WithCoefficients_OfTheTwoElements_AddUpToTheirDivisor()
    {
        for (var first = -60; first <= 60; first++)
        {
            for (var second = -60; second <= 60; second++)
            {
                var (divisor, ofFirst, ofSecond) = EuclideanAlgorithm.WithCoefficients<CheckedInteger<int>, int>(first, second);

                Assert.Equal(divisor, (ofFirst * first) + (ofSecond * second));
                Assert.Equal(BigInteger.GreatestCommonDivisor(first, second), Math.Abs(divisor));
            }
        }

        var (left, right) = ((BigInteger.One << 100) + 1, (BigInteger.One << 90) + 7);
        var (shared, s, t) = EuclideanAlgorithm.WithCoefficients<WordInteger<ArrayWords>, WordInteger<ArrayWords>>(
            WordIntegers.Of<ArrayWords>(left), WordIntegers.Of<ArrayWords>(right));

        Assert.Equal(WordIntegers.ValueOf(shared), (WordIntegers.ValueOf(s) * left) + (WordIntegers.ValueOf(t) * right));
        Assert.Equal(BigInteger.GreatestCommonDivisor(left, right), BigInteger.Abs(WordIntegers.ValueOf(shared)));
    }

    // The coefficients of the largest longs still fit, which is what lets ExtendedEuclid compute in a checked ring.
    [Fact]
    public void WithCoefficients_OfTheLargestNumbers_StayInTheType()
    {
        var (divisor, first, second) = EuclideanAlgorithm.WithCoefficients<CheckedInteger<long>, long>(long.MaxValue, long.MaxValue - 1);

        Assert.Equal((1L, 1L, -1L), (divisor, first, second));
    }
}
