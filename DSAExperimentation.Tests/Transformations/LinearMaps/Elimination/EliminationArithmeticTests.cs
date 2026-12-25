using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

public sealed class EliminationArithmeticTests
{
    // The largest prime whose residues still have products that fit a long.
    private const long LargestPrime = 3_037_000_493;

    [Fact]
    public void ResidueArithmetic_ModuloTheLargestPrime_StaysWithinALong()
    {
        long[] values = [0, 1, 2, LargestPrime / 2, LargestPrime - 2, LargestPrime - 1];

        foreach (var (value, times, other) in from value in values from times in values from other in values select (value, times, other))
        {
            var expected = BigInteger.ModPow(value - ((BigInteger)times * other) + ((BigInteger)LargestPrime * LargestPrime), 1, LargestPrime);

            Assert.Equal(expected, ResidueArithmetic<ModuloLargestPrime>.TakeAway(value, times, other));
        }
    }

    [Fact]
    public void ResidueArithmetic_AgreesWithItsFieldsOwnOperations()
    {
        var random = new Random(34);

        for (var trial = 0; trial < 500; trial++)
        {
            var (value, times, other) = (random.NextInt64(LargestPrime), random.NextInt64(LargestPrime), random.NextInt64(1, LargestPrime));

            Assert.Equal(Field.TakeAway(value, times, other), ResidueArithmetic<ModuloLargestPrime>.TakeAway(value, times, other));
            Assert.Equal(
                Field.Divide(value, Field.DivisorFrom(other)),
                ResidueArithmetic<ModuloLargestPrime>.Divide(value, ResidueArithmetic<ModuloLargestPrime>.DivisorFrom(other)));
        }
    }

    [Fact]
    public void FieldArithmetic_DividesByTheInverseOnceFound()
    {
        var divisor = FieldArithmetic<Rational, Rational>.DivisorFrom(new Rational(3, 7));

        Assert.Equal(new Rational(7, 3), divisor);
        Assert.Equal(new Rational(14, 9), FieldArithmetic<Rational, Rational>.Divide(new Rational(2, 3), divisor));
        Assert.Equal(new Rational(1, 6), FieldArithmetic<Rational, Rational>.TakeAway(new Rational(2, 3), new Rational(1, 4), 2));
    }

    // Multiplied by the rounded inverse, 1 / 49 · 49 is not 1; divided once, 49 / 49 is.
    [Fact]
    public void RoundedArithmetic_RoundsAQuotientOnce()
    {
        var divisor = RoundedArithmetic<double>.DivisorFrom(49.0);

        Assert.NotEqual(1.0, 1.0 / 49.0 * 49.0);
        Assert.Equal(1.0, RoundedArithmetic<double>.Divide(49.0, divisor));
        Assert.False(RoundedArithmetic<double>.IsZero(double.Epsilon));
        Assert.True(RoundedArithmetic<double>.IsZero(-0.0));
    }

    private readonly struct ModuloLargestPrime : IPrimeModulus
    {
        public static long Value => LargestPrime;
    }

    private static class Field
    {
        public static long DivisorFrom(long pivot) => FieldArithmetic<long, PrimeField<ModuloLargestPrime>>.DivisorFrom(pivot);

        public static long Divide(long value, long divisor) => FieldArithmetic<long, PrimeField<ModuloLargestPrime>>.Divide(value, divisor);

        public static long TakeAway(long value, long times, long other) =>
            FieldArithmetic<long, PrimeField<ModuloLargestPrime>>.TakeAway(value, times, other);
    }
}
