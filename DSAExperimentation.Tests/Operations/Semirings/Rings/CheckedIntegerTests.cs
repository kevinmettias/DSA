using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings;

// CheckedInteger over the narrowest integers, on every pair of them, against arithmetic that has room for every answer:
// each result is the right one, or it does not fit and is refused.
public sealed partial class CheckedIntegerTests
{
    private static readonly int[] All = [.. Enumerable.Range(sbyte.MinValue, 256)];

    [Fact]
    public void Combine_OfEveryPairOfBytes_IsRightOrRefused() =>
        AssertOnEveryPair(CheckedInteger<sbyte>.Combine, (left, right) => left + right);

    [Fact]
    public void Multiply_OfEveryPairOfBytes_IsRightOrRefused() =>
        AssertOnEveryPair(CheckedInteger<sbyte>.Multiply, (left, right) => left * right);

    [Fact]
    public void Invert_OfEveryByte_IsRightOrRefused() =>
        AssertOnEveryPair((left, _) => CheckedInteger<sbyte>.Invert(left), (left, _) => -left);

    [Fact]
    public void LessThanOrEqual_OfEveryPairOfBytes_IsTheirOrder()
    {
        foreach (var left in All)
        {
            Assert.All(All, right => Assert.Equal(left <= right, CheckedInteger<sbyte>.LessThanOrEqual((sbyte)left, (sbyte)right)));
        }
    }

    [Fact]
    public void DivideWithRemainder_OfEveryPairOfBytes_IsRightOrRefused()
    {
        AssertOnEveryPair((left, right) => CheckedInteger<sbyte>.DivideWithRemainder(left, right).Quotient, (left, right) => left / right);

        foreach (var left in All)
        {
            Assert.All(All.Where(right => right != 0 && (left, right) != (sbyte.MinValue, -1)), right =>
                Assert.Equal(left % right, CheckedInteger<sbyte>.DivideWithRemainder((sbyte)left, (sbyte)right).Remainder));
        }
    }

    // The wide types throw for this quotient by themselves and the narrow ones answer the dividend. Both are refused here.
    [Fact]
    public void DivideWithRemainder_OfTheSmallestValueByMinusOne_IsRefusedInEveryWidth()
    {
        Assert.Throws<OverflowException>(() => CheckedInteger<short>.DivideWithRemainder(short.MinValue, -1));
        Assert.Throws<OverflowException>(() => CheckedInteger<int>.DivideWithRemainder(int.MinValue, -1));
        Assert.Throws<OverflowException>(() => CheckedInteger<long>.DivideWithRemainder(long.MinValue, -1));
        Assert.Throws<OverflowException>(() => CheckedInteger<Int128>.DivideWithRemainder(Int128.MinValue, -1));
        Assert.Equal((-(BigInteger)long.MinValue, BigInteger.Zero), CheckedInteger<BigInteger>.DivideWithRemainder(long.MinValue, -1));
    }

    [Fact]
    public void Identity_AndOne_AreZeroAndOne() => Assert.Equal((0, 1), (CheckedInteger<int>.Identity, CheckedInteger<int>.One));

    private static void AssertOnEveryPair(Func<sbyte, sbyte, sbyte> computed, Func<int, int, int> exact)
    {
        foreach (var left in All)
        {
            foreach (var right in All)
            {
                if (Record.Exception(() => exact(left, right)) is DivideByZeroException)
                {
                    Assert.Throws<DivideByZeroException>(() => computed((sbyte)left, (sbyte)right));
                }
                else if (exact(left, right) is >= sbyte.MinValue and <= sbyte.MaxValue)
                {
                    Assert.Equal(exact(left, right), computed((sbyte)left, (sbyte)right));
                }
                else
                {
                    Assert.Throws<OverflowException>(() => computed((sbyte)left, (sbyte)right));
                }
            }
        }
    }
}
