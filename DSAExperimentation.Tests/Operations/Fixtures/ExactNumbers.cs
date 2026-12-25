using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Operations.Fixtures;

// A double is a whole number times a power of two, so the fraction it stands for is known exactly, and a sum or product
// of doubles can be compared with the one that nothing was rounded in.
internal static class ExactNumbers
{
    private const int FractionBits = 52;

    public static Rational Of(double value)
    {
        if (value == 0)
        {
            return Rational.Identity;
        }

        var exponent = Math.ILogB(value) - FractionBits;
        BigInteger digits = new(Math.ScaleB(value, -exponent));

        return exponent < 0 ? new(digits, BigInteger.One << -exponent) : new(digits << exponent, BigInteger.One);
    }

    public static double Distance(Rational left, Rational right)
    {
        var difference = left - right;

        return (double)BigInteger.Abs(difference.Numerator) / (double)difference.Denominator;
    }
}
