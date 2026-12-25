using System.Numerics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.Values.Numbers;

// The unit roundoff against IEEE 754's own precisions, 53, 24 and 11 bits, and against what it is defined to be: the
// distance above 1 at which rounding starts to give something other than 1.
public sealed class RoundingErrorTests
{
    [Fact]
    public void Unit_IsHalfTheGapAboveOne_ForEachPrecision()
    {
        Assert.Equal(Math.ScaleB(1, -53), RoundingError.Unit<double>());
        Assert.Equal(Math.ScaleB(1, -24), RoundingError.Unit<float>());
        Assert.Equal(Math.ScaleB(1, -11), RoundingError.Unit<Half>());
    }

    [Fact]
    public void Unit_IsWhereRoundingLeavesOne()
    {
        var unit = RoundingError.Unit<double>();

        Assert.Equal(1, 1 + unit);
        Assert.Equal(Math.BitIncrement(1.0), 1 + Math.BitIncrement(unit));
    }

    // 0.1 + 0.2 and its like, the exact sum and product taken in whole numbers of a power of two.
    [Fact]
    public void Unit_BoundsTheErrorOfOneSumAndOneProduct()
    {
        const int trials = 20_000;
        const int scale = 80;
        var random = new Random(2026);
        var unit = RoundingError.Unit<double>();

        for (var trial = 0; trial < trials; trial++)
        {
            var (left, right) = (1 + random.NextDouble(), 1 + random.NextDouble());

            AssertWithin(Exact(left) + Exact(right), Exact(left + right));
            AssertWithin((Exact(left) * Exact(right)) >> scale, Exact(left * right));
        }

        void AssertWithin(BigInteger exact, BigInteger found) =>
            Assert.True((double)BigInteger.Abs(exact - found) <= unit * (double)exact);

        static BigInteger Exact(double value) => new(Math.ScaleB(value, scale));
    }
}
