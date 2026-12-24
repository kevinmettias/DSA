using DSAExperimentation.Domain.Computing.FixedPointArithmetic;

namespace DSAExperimentation.Tests.Domain.Computing.FixedPointArithmetic;

// Fixed-point arithmetic: raw scaling and rounding, exact adds and multiplies on representable
// values, truncation toward zero, and mismatched formats or zero divisors refused.
public sealed class FixedPointTests
{
    [Fact]
    public void Conversions_RoundAndScaleByTheBinaryPoint()
    {
        Assert.Equal(384, FixedPoint.FromDouble(1.5, 8).Raw);
        Assert.Equal(26, FixedPoint.FromDouble(0.1, 8).Raw);
        Assert.Equal(-320, FixedPoint.FromDouble(-1.25, 8).Raw);
        Assert.Equal(512, FixedPoint.FromInt(2, 8).Raw);
        Assert.Equal(1.5, FixedPoint.FromRaw(384, 8).ToDouble(), 12);
        Assert.Equal(0.0, FixedPoint.Zero(8).ToDouble());
    }

    [Fact]
    public void Arithmetic_UsesExactIntegerScalingAndTruncatesTowardZero()
    {
        var three = FixedPoint.FromDouble(3.0, 8);
        var two = FixedPoint.FromDouble(2.0, 8);
        var product = FixedPoint.Multiply(FixedPoint.FromRaw(3, 2), FixedPoint.FromRaw(3, 2));

        Assert.Equal(5.0, (three + two).ToDouble(), 12);
        Assert.Equal(1.0, (three - two).ToDouble(), 12);
        Assert.Equal(6.0, (three * two).ToDouble(), 12);
        Assert.Equal(1.5, (three / two).ToDouble(), 12);
        Assert.Equal(-1.5, (-three / two).ToDouble(), 12);
        Assert.Equal(2, product.Raw);
        Assert.Equal(0.5, product.ToDouble(), 12);
    }

    [Fact]
    public void InvalidOperands_AreRefused()
    {
        Assert.Throws<ArgumentException>(() => FixedPoint.Add(FixedPoint.FromInt(1, 8), FixedPoint.FromInt(1, 16)));
        Assert.Throws<DivideByZeroException>(() => FixedPoint.Divide(FixedPoint.FromInt(1, 8), FixedPoint.Zero(8)));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedPoint.FromRaw(0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedPoint.FromRaw(0, FixedPoint.MaxFractionalBits + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedPoint.Zero(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedPoint.Zero(FixedPoint.MaxFractionalBits + 1));
    }

    // 2^40 * 2^32 = 2^72 does not fit in 64 bits; -2 * 2^62 = -2^63 is the last value that does.
    [Fact]
    public void FromInt_ThrowsExactlyWhenTheScaledValueLeavesTheRawRange()
    {
        Assert.Throws<OverflowException>(() => FixedPoint.FromInt(1L << 40, 32));
        Assert.Throws<OverflowException>(() => FixedPoint.FromInt(2, FixedPoint.MaxFractionalBits));
        Assert.Throws<OverflowException>(() => FixedPoint.FromInt(-3, FixedPoint.MaxFractionalBits));
        Assert.Equal(1L << 62, FixedPoint.FromInt(1, FixedPoint.MaxFractionalBits).Raw);
        Assert.Equal(long.MinValue, FixedPoint.FromInt(-2, FixedPoint.MaxFractionalBits).Raw);
    }
}
