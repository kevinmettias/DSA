using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Tests.Domain.Computing.FloatingPoint;

public sealed class CommonIntegerMultipleTests
{
    // 0.75 = 3/4, -2 = -8/4 and 0.25 = 1/4, so the integers stand in the ratio 3 : -8 : 1.
    [Fact]
    public void Of_KeepsEveryRatio()
    {
        var multiples = CommonIntegerMultiple.Of([0.75, -2.0, 0.25, 0.0]);

        Assert.Equal(3 * multiples[2], multiples[0]);
        Assert.Equal(-8 * multiples[2], multiples[1]);
        Assert.Equal(1, multiples[2].Sign);
        Assert.Equal(BigInteger.Zero, multiples[3]);
    }

    [Fact]
    public void Of_SpansTheWholeRangeOfDouble()
    {
        var multiples = CommonIntegerMultiple.Of([double.MaxValue, double.Epsilon]);

        Assert.Equal(new BigInteger(double.MaxValue) << 1074, multiples[0] / multiples[1]);
        Assert.Empty(CommonIntegerMultiple.Of([]));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Of_RefusesAValueWithNoIntegerMultiple(double value) =>
        Assert.Throws<ArgumentException>(() => CommonIntegerMultiple.Of([1.0, value]));
}
