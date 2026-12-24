using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// The interval lattice: hull and intersection with absorption and the lattice laws including the
// empty bottom, inclusion monotonicity of the elementary interval operations, and the fixed-point
// soundness of an inclusion-monotone interval iteration.
public sealed class IntervalTests
{
    private static readonly Interval[] Samples =
    [
        Interval.Empty,
        Interval.Of(0.0, 1.0),
        Interval.Singleton(2.0),
        Interval.Of(-1.0, 3.0),
        Interval.Of(2.0, 4.0),
    ];

    [Fact]
    public void JoinIsHull_AndMeetIsIntersection()
    {
        Assert.Equal(Interval.Of(-1.0, 3.0), Interval.Join(Interval.Of(-1.0, 1.0), Interval.Of(0.0, 3.0)));
        Assert.Equal(Interval.Of(0.0, 1.0), Interval.Meet(Interval.Of(-1.0, 1.0), Interval.Of(0.0, 3.0)));
        Assert.Equal(Interval.Empty, Interval.Meet(Interval.Of(0.0, 1.0), Interval.Of(2.0, 3.0)));
        Assert.Equal(Interval.Of(2.0, 4.0), Interval.Join(Interval.Empty, Interval.Of(2.0, 4.0)));
        Assert.True(Interval.Of(0.0, 1.0).IsSubsetOf(Interval.Of(-1.0, 2.0)));
        Assert.True(Interval.Empty.IsSubsetOf(Interval.Of(0.0, 1.0)));
        Assert.False(Interval.Of(0.0, 2.0).IsSubsetOf(Interval.Of(0.0, 1.0)));
    }

    [Fact]
    public void LatticeLaws_HoldIncludingEmpty()
    {
        foreach (var value in Samples)
        {
            Assert.Equal(value, Interval.Meet(value, value));
            Assert.Equal(value, Interval.Join(value, value));

            foreach (var other in Samples)
            {
                Assert.Equal(Interval.Meet(value, other), Interval.Meet(other, value));
                Assert.Equal(Interval.Join(value, other), Interval.Join(other, value));
                Assert.Equal(value, Interval.Meet(value, Interval.Join(value, other)));
                Assert.Equal(value, Interval.Join(value, Interval.Meet(value, other)));

                foreach (var third in Samples)
                {
                    Assert.Equal(
                        Interval.Meet(Interval.Meet(value, other), third),
                        Interval.Meet(value, Interval.Meet(other, third)));
                    Assert.Equal(
                        Interval.Join(Interval.Join(value, other), third),
                        Interval.Join(value, Interval.Join(other, third)));
                }
            }
        }
    }

    [Fact]
    public void ElementaryOperations_AreInclusionMonotone()
    {
        var leftSmall = Interval.Of(0.0, 1.0);
        var leftLarge = Interval.Of(-1.0, 2.0);
        var rightSmall = Interval.Of(1.0, 3.0);
        var rightLarge = Interval.Of(0.0, 4.0);

        Assert.True(Interval.Add(leftSmall, rightSmall).IsSubsetOf(Interval.Add(leftLarge, rightLarge)));
        Assert.True(Interval.Subtract(leftSmall, rightSmall).IsSubsetOf(Interval.Subtract(leftLarge, rightLarge)));
        Assert.True(Interval.Multiply(leftSmall, rightSmall).IsSubsetOf(Interval.Multiply(leftLarge, rightLarge)));
        Assert.True(Interval.Scale(leftSmall, 2.0).IsSubsetOf(Interval.Scale(leftLarge, 2.0)));
        Assert.True(Interval.Scale(leftSmall, -2.0).IsSubsetOf(Interval.Scale(leftLarge, -2.0)));
    }

    [Fact]
    public void FixedPointIteration_KeepsTheFixedPointEnclosed()
    {
        // f(x) = x / 2 + 1 has the fixed point 2; [0, 10] contains it, and the interval extension of
        // the inclusion-monotone map narrows around it while always containing it.
        var current = Interval.Of(0.0, 10.0);

        for (var step = 0; step < 8; step++)
        {
            current = Interval.Add(Interval.Scale(current, 0.5), Interval.Singleton(1.0));
            Assert.True(current.Contains(2.0));
            Assert.True(current.Low >= 0.0 && current.High <= 10.0);
        }

        Assert.True(current.IsSubsetOf(Interval.Of(1.0, 2.1)));
    }

    // Zero times any real number is zero, however long the other interval is.
    [Fact]
    public void Multiply_ByAnUnboundedInterval_TakesZeroTimesItsPointsAsZero()
    {
        var unbounded = Interval.Of(1.0, double.PositiveInfinity);

        Assert.Equal(Interval.Of(0.0, double.PositiveInfinity), Interval.Multiply(Interval.Of(0.0, 1.0), unbounded));
        Assert.Equal(Interval.Singleton(0.0), Interval.Scale(unbounded, 0.0));
        Assert.Equal(Interval.Of(double.NegativeInfinity, -2.0), Interval.Scale(unbounded, -2.0));
    }

    // 10^16 + 1 is not a double, so a sum rounded to the nearest one would leave the exact answer outside.
    [Fact]
    public void Operations_ThatRound_StillEncloseTheExactResult()
    {
        var sum = Interval.Add(Interval.Add(Interval.Singleton(1e16), Interval.Singleton(1.0)), Interval.Singleton(-1e16));

        Assert.True(sum.Contains(1.0));
        Assert.Equal(Interval.Singleton(3.0), Interval.Add(Interval.Singleton(1.0), Interval.Singleton(2.0)));
        Assert.Equal(Interval.Singleton(6.0), Interval.Multiply(Interval.Singleton(2.0), Interval.Singleton(3.0)));

        var random = new Random(20261224);

        for (var round = 0; round < 2_000; round++)
        {
            var left = random.NextDouble() * Math.Pow(10.0, random.Next(-20, 20));
            var right = (random.NextDouble() - 0.5) * Math.Pow(10.0, random.Next(-20, 20));

            AssertEncloses(Exact(left) + Exact(right), Interval.Add(Interval.Singleton(left), Interval.Singleton(right)));
            AssertEncloses(Exact(left) - Exact(right), Interval.Subtract(Interval.Singleton(left), Interval.Singleton(right)));
            AssertEncloses(Exact(left) * Exact(right), Interval.Multiply(Interval.Singleton(left), Interval.Singleton(right)));
            AssertEncloses(Exact(left) * Exact(right), Interval.Scale(Interval.Singleton(left), right));
        }
    }

    // The product of two tiny numbers is below every positive double and not zero.
    [Fact]
    public void Multiply_BelowTheSmallestDouble_StillEnclosesTheProduct()
    {
        var product = Interval.Multiply(Interval.Singleton(1e-200), Interval.Singleton(1e-200));

        Assert.True(product.Low >= 0.0 && product.High > 0.0);
    }

    private static void AssertEncloses(Rational exact, Interval interval)
    {
        Assert.True(Exact(interval.Low).CompareTo(exact) <= 0);
        Assert.True(exact.CompareTo(Exact(interval.High)) <= 0);
        Assert.True(interval.High <= Math.BitIncrement(interval.Low));
    }

    // Every double is an integer times a power of two, so its exact value is a fraction.
    private static Rational Exact(double value)
    {
        var bits = BitConverter.DoubleToInt64Bits(value);
        var exponent = (int)((bits >> 52) & 0x7FF);
        var mantissa = bits & 0xFFFFFFFFFFFFF;
        var scaled = exponent == 0 ? mantissa : mantissa | 0x10000000000000;
        var shift = Math.Max(exponent, 1) - 1075;
        var signed = new BigInteger(bits < 0 ? -scaled : scaled);

        return shift >= 0 ? new Rational(signed << shift, 1) : new Rational(signed, BigInteger.One << -shift);
    }
}
