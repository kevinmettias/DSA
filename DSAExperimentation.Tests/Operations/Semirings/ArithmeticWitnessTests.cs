using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Values.Numbers.DualNumbers;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Semirings;

using BigFraction = Fraction<CheckedInteger<BigInteger>, BigInteger>;

// What each witness of IArithmetic says its integers, differences and quotients are.
public sealed class ArithmeticWitnessTests
{
    private static readonly long[] Integers = [0, 1, -1, 2, 7, -12, 1000, long.MaxValue, long.MinValue, long.MinValue + 1];

    [Fact]
    public void FromInteger_IsTheIntegerItself()
    {
        Assert.All(Integers, value => Assert.Equal(value, IntegerArithmetic<CheckedInteger<long>, long>.FromInteger(value)));
        Assert.All(Integers, value => Assert.Equal(value, IntegerArithmetic<CheckedInteger<BigInteger>, BigInteger>.FromInteger(value)));
        Assert.All(Integers, value => Assert.Equal(new BigFraction(value, 1), FieldArithmetic<BigFraction, BigFraction>.FromInteger(value)));
        Assert.All(Integers, value => Assert.Equal((double)value, FloatingPlusTimes<double>.FromInteger(value)));
        Assert.All(Integers, value => Assert.Equal(new DualNumber(value, 0), DualNumber.FromInteger(value)));
    }

    [Fact]
    public void FromInteger_ThatDoesNotFit_IsRefused() =>
        Assert.Throws<OverflowException>(() => IntegerArithmetic<CheckedInteger<int>, int>.FromInteger(1L << 31));

    [Fact]
    public void Integers_SubtractAndDivideAsTheirOperatorsDo()
    {
        for (var left = -20; left <= 20; left++)
        {
            for (var right = -20; right <= 20; right++)
            {
                Assert.Equal(left - right, IntegerArithmetic<CheckedInteger<int>, int>.Subtract(left, right));
                if (right != 0)
                {
                    Assert.Equal(left / right, IntegerArithmetic<CheckedInteger<int>, int>.Divide(left, right));
                }
            }
        }
    }

    [Fact]
    public void Fractions_DividingUndoesMultiplying()
    {
        BigFraction[] values = [new(1, 3), new(-5, 2), new(7, 1), new(-1, 9)];
        Assert.All(values, left => Assert.All(values, right =>
        {
            Assert.Equal(left, FieldArithmetic<BigFraction, BigFraction>.Divide(FieldArithmetic<BigFraction, BigFraction>.Multiply(left, right), right));
            Assert.Equal(left, FieldArithmetic<BigFraction, BigFraction>.Subtract(FieldArithmetic<BigFraction, BigFraction>.Add(left, right), right));
        }));
    }

    // Powers of two, so that nothing rounds.
    [Fact]
    public void DualNumbers_DividingUndoesMultiplying()
    {
        DualNumber[] values = [new(1, 0), new(2, 1), new(-0.5, 4), new(4, -2)];
        Assert.All(values, left => Assert.All(values, right =>
        {
            Assert.Equal(left, DualNumber.Divide(DualNumber.Multiply(left, right), right));
            Assert.Equal(left, DualNumber.Subtract(DualNumber.Add(left, right), right));
        }));
    }
}
