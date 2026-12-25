using System.Numerics;
using DSAExperimentation.Operations.Rings;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Tests.Operations.Rings;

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
}
