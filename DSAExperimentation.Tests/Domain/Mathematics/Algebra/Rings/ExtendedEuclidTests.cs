using DSAExperimentation.Domain.Mathematics.NumberTheory;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

// Bézout's identity holds for seeded random pairs, whose divisor is the one GreatestCommonDivisor
// finds; a zero on either side leaves the other number as the divisor; 240 and 46 give 2 = -9 x 240 +
// 47 x 46, the worked example; and a negative number is refused.
public sealed partial class ExtendedEuclidTests
{
    private const int RandomPairs = 1_000;

    [Fact]
    public void Of_RandomPairs_SatisfyBezoutsIdentityWithTheirGreatestCommonDivisor()
    {
        var random = new Random(1740);

        for (var pair = 0; pair < RandomPairs; pair++)
        {
            long first = random.Next(0, 1_000_000_000);
            long second = random.Next(0, 1_000_000_000);
            var (divisor, firstCoefficient, secondCoefficient) = ExtendedEuclid.Of(first, second);

            Assert.Equal(GreatestCommonDivisor.Of(first, second), divisor);
            Assert.Equal(divisor, (firstCoefficient * first) + (secondCoefficient * second));
        }
    }

    [Theory]
    [InlineData(12, 0, 12, 1, 0)]
    [InlineData(0, 5, 5, 0, 1)]
    [InlineData(240, 46, 2, -9, 47)]
    public void Of_ExamplesWorkedByHand_AreTheirDivisorAndCoefficients(long first, long second, long divisor, long firstCoefficient, long secondCoefficient)
        => Assert.Equal((divisor, firstCoefficient, secondCoefficient), ExtendedEuclid.Of(first, second));

    [Fact]
    public void Of_ANegativeNumber_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => ExtendedEuclid.Of(-3, 4));
}
