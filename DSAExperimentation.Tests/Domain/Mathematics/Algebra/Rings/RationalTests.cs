using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

public sealed class RationalTests
{
    [Fact]
    public void EqualNumbers_AreWrittenInOneWay()
    {
        var number = new Rational(6, -4);

        Assert.Equal(new Rational(-3, 2), number);
        Assert.Equal((new BigInteger(-3), new BigInteger(2)), (number.Numerator, number.Denominator));
        Assert.Equal("-3/2", number.ToString());
        Assert.Equal(default, new Rational(0, -7));
        Assert.Equal(BigInteger.One, default(Rational).Denominator);
    }

    // 1 = 1/2 + 1/3 + 1/7 + 1/43 + 1/(43·42), the start of Sylvester's sequence.
    [Fact]
    public void SylvestersUnitFractions_AddUpToOne()
    {
        long[] denominators = [2, 3, 7, 43, 43 * 42];

        Assert.Equal(Rational.One, denominators.Aggregate(Rational.Identity, (sum, denominator) => sum + new Rational(1, denominator)));
    }

    // Whole numbers below 2⁵³ over a power of two are exact doubles, and so are sums and products of small ones.
    [Fact]
    public void DyadicNumbers_BehaveAsTheirDoubles()
    {
        var random = new Random(5);
        for (var round = 0; round < 2_000; round++)
        {
            var (left, right) = (random.Next(-5_000, 5_000), random.Next(-5_000, 5_000));
            var (first, second) = (new Rational(left, 64), new Rational(right, 1024));
            var (one, other) = (left / 64.0, right / 1024.0);

            Assert.Equal(one + other, Value(first + second));
            Assert.Equal(one - other, Value(first - second));
            Assert.Equal(one * other, Value(first * second));
            Assert.Equal(one < other, first < second);
            Assert.Equal(one >= other, first >= second);
            Assert.Equal(Math.Sign(one), first.Sign);
            if (right != 0)
            {
                Assert.Equal(first, first / second * second);
                Assert.Equal(Rational.One, Rational.MultiplicativeInverse(second) * second);
            }
        }

        static double Value(Rational number) => (double)number.Numerator / (double)number.Denominator;
    }

    [Fact]
    public void DivisionByZero_IsRefused()
    {
        Assert.Throws<DivideByZeroException>(() => new Rational(1, 0));
        Assert.Throws<DivideByZeroException>(() => Rational.MultiplicativeInverse(0));
    }
}
