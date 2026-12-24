using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ShorReductionTests
{
    // 7 has order 4 modulo 15, so the 256 outcomes peak at multiples of 64. A quarter and three quarters reveal the 4;
    // zero and a half do not. 2 has order 6 modulo 21: 43/256 is near 1/6, and 85/256 is near 2/6, which reads as 1/3.
    // 4 has order 2 modulo 15. A quarter gives the denominator 4, which is a multiple of the order and not the order.
    [Theory]
    [InlineData(64, 7, 15, 4)]
    [InlineData(192, 7, 15, 4)]
    [InlineData(0, 7, 15, null)]
    [InlineData(128, 7, 15, null)]
    [InlineData(64, 4, 15, 2)]
    [InlineData(43, 2, 21, 6)]
    [InlineData(213, 2, 21, 6)]
    [InlineData(85, 2, 21, null)]
    public void OneOutcome_RevealsTheOrderOrNothing(int outcome, int a, int modulus, int? expected) =>
        Assert.Equal(expected, ShorReduction.OrderFromOutcome(outcome, 8, a, modulus));

    // For every base and modulus the circuit accepts, some outcome of nine bits reads as the order and none as anything
    // else. Eight bits are too few: no outcome of 256 reads as the order 40 modulo 41.
    [Fact]
    public void SomeOutcome_RevealsTheOrderOfEveryBase()
    {
        const int PrecisionBits = 9;

        for (var modulus = 2; modulus <= 63; modulus++)
        {
            foreach (var a in Enumerable.Range(1, modulus - 1).Where(a => BigInteger.GreatestCommonDivisor(a, modulus) == 1))
            {
                var readings = Enumerable.Range(0, 1 << PrecisionBits)
                    .Select(outcome => ShorReduction.OrderFromOutcome(outcome, PrecisionBits, a, modulus))
                    .OfType<int>()
                    .Distinct();

                Assert.Equal([ShorsAlgorithm.FindOrder(a, modulus)], readings);
            }
        }

        Assert.DoesNotContain(
            Enumerable.Range(0, 256), outcome => ShorReduction.OrderFromOutcome(outcome, 8, 6, 41) is not null);
    }

    // Half of the measurements of the order 4 succeed, so it takes two on average.
    [Fact]
    public void Order_IsFoundFromAFewMeasurements()
    {
        var runs = Enumerable.Range(0, 40).Select(seed => ShorReduction.FindOrder(7, 15, (ulong)seed)).ToArray();

        Assert.All(runs, run => Assert.Equal(4, run.Order));
        Assert.InRange(runs.Average(run => run.Measurements), 1.3, 2.9);
    }

    [Theory]
    [InlineData(2, 21, 6)]
    [InlineData(2, 33, 10)]
    [InlineData(3, 35, 12)]
    [InlineData(4, 33, 5)]
    [InlineData(6, 41, 40)]
    [InlineData(2, 53, 52)]
    [InlineData(3, 58, 28)]
    [InlineData(2, 61, 60)]
    public void Order_MatchesRepeatedMultiplication(int a, int modulus, int expected)
    {
        Assert.Equal(expected, ShorReduction.FindOrder(a, modulus).Order);
        Assert.Equal(expected, ShorsAlgorithm.FindOrder(a, modulus));
    }

    [Theory]
    [InlineData(15, 3, 5)]
    [InlineData(21, 3, 7)]
    [InlineData(33, 3, 11)]
    [InlineData(35, 5, 7)]
    [InlineData(22, 2, 11)]
    public void Composite_IsFactored(int composite, int first, int second) =>
        Assert.Equal((first, second), ShorReduction.Factor(composite));

    // Modulo a prime or a power of an odd prime only 1 and -1 square to 1, so no order gives a factor.
    [Theory]
    [InlineData(7)]
    [InlineData(13)]
    [InlineData(9)]
    [InlineData(41)]
    [InlineData(53)]
    [InlineData(61)]
    public void PrimeAndPrimePower_GiveNoFactor(int value) => Assert.Null(ShorReduction.Factor(value));
}
