using System.Numerics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.Values.Numbers;

// The unit roundoff against IEEE 754's own precisions, 53, 24 and 11 bits, and against what it is defined to be: the
// distance above 1 at which rounding starts to give something other than 1. The bound on a chain is held against the
// largest error the chain can have, computed in whole numbers.
public sealed partial class RoundingErrorTests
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

    // k operations that all round the same way as far as they can multiply the result by (1 + u)^k, or by (1 - u)^k. Over
    // Half, u is 2^-11, so the powers are whole numbers over 2^(11k).
    [Fact]
    public void Accumulated_CoversTheWorstChainOfEveryLength()
    {
        const int bits = 11;
        const int longest = 1500;
        var unit = RoundingError.Unit<Half>();

        for (var operations = 1; operations <= longest; operations++)
        {
            var one = BigInteger.One << (bits * operations);
            var above = BigInteger.Pow((1 << bits) + 1, operations) - one;
            var below = one - BigInteger.Pow((1 << bits) - 1, operations);
            var allowed = RoundingError.Accumulated(unit, operations);

            // The bound times 2^40, rounded down, against the errors times the same.
            var scaled = new BigInteger(Math.ScaleB(allowed, 40)) << (bits * operations);
            Assert.True(BigInteger.Max(above, below) << 40 <= scaled + one, $"{operations} operations");
        }
    }

    [Fact]
    public void Accumulated_OfNothingRounded_IsZero()
    {
        Assert.Equal(0, RoundingError.Accumulated(0, long.MaxValue));
        Assert.Equal(0, RoundingError.Accumulated(RoundingError.Unit<double>(), 0));
    }

    // At 2048 operations over Half the errors can add up to the whole result.
    [Fact]
    public void Accumulated_WhereNothingWouldBeKnown_Refuses()
    {
        var unit = RoundingError.Unit<Half>();

        Assert.Equal(2047, RoundingError.Accumulated(unit, 2047));
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundingError.Accumulated(unit, 2048));
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundingError.Accumulated(unit, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundingError.Accumulated(-unit, 1));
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
