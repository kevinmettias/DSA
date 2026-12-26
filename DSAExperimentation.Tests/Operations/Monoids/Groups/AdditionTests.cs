using System.Numerics;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Operations.Monoids.Groups;

// Addition serves three positions of the element-algebra chain at once - monoid for SegmentTree,
// abelian group for FenwickTree, integer module for RangeFenwickTree - so each position's law is
// pinned here.
public sealed partial class AdditionTests
{
    private const int FirstAddend = 3;
    private const int SecondAddend = 4;
    private const int ExpectedSum = 7;
    private const int SoleValue = 5;
    private const int ScaleCount = 5;
    private const int ExpectedScaledProduct = 20;

    [Fact]
    public void Identity_IsZero() => Assert.Equal(0, Addition<int>.Identity);

    [Fact]
    public void Combine_AddsBothValues() => Assert.Equal(ExpectedSum, Addition<int>.Combine(FirstAddend, SecondAddend));

    [Fact]
    public void Combine_WithIdentity_ReturnsOtherValueUnchanged() =>
        Assert.Equal(SoleValue, Addition<int>.Combine(Addition<int>.Identity, SoleValue));

    [Fact]
    public void Invert_NegatesValue() => Assert.Equal(-SoleValue, Addition<int>.Invert(SoleValue));

    // The group law FenwickTree's range query rests on: a value combined with its inverse is the identity.
    [Fact]
    public void Combine_WithInvertOfSameValue_ReturnsIdentity() =>
        Assert.Equal(Addition<int>.Identity, Addition<int>.Combine(SoleValue, Addition<int>.Invert(SoleValue)));

    // The scaled-group law RangeFenwickTree rests on: Scale(value, count) equals combining value count times.
    [Fact]
    public void Scale_EqualsRepeatedCombine()
    {
        var repeated = Enumerable.Repeat(SecondAddend, ScaleCount).Aggregate(Addition<int>.Identity, Addition<int>.Combine);

        Assert.Equal(ExpectedScaledProduct, Addition<int>.Scale(SecondAddend, ScaleCount));
        Assert.Equal(repeated, Addition<int>.Scale(SecondAddend, ScaleCount));
    }

    // The same law in every width, for more copies than the narrow ones can count. The three ways to take a multiple are
    // checked together: the module's own, a range update of a sum, and an integer written in the type's arithmetic.
    [Fact]
    public void AMultiple_InEveryWidth_IsWhatTheSumOfTheCopiesWrapsTo()
    {
        IsTheSumOfTheCopies<byte>();
        IsTheSumOfTheCopies<sbyte>();
        IsTheSumOfTheCopies<ushort>();
        IsTheSumOfTheCopies<short>();
        IsTheSumOfTheCopies<uint>();
        IsTheSumOfTheCopies<int>();
        IsTheSumOfTheCopies<ulong>();
        IsTheSumOfTheCopies<long>();
        IsTheSumOfTheCopies<UInt128>();
        IsTheSumOfTheCopies<BigInteger>();
    }

    // 65 536 copies are more than any 16-bit type can count, and adding them up one by one is what the law compares with.
    private static void IsTheSumOfTheCopies<TElement>()
        where TElement : IBinaryInteger<TElement>
    {
        const int Copies = 65_537;
        var seven = TElement.CreateChecked(SecondAddend + FirstAddend);

        foreach (var value in new[] { TElement.One, seven, Addition<TElement>.Invert(TElement.One), Addition<TElement>.Invert(seven) })
        {
            var (sum, ones) = (TElement.Zero, TElement.Zero);

            for (var copies = 0; copies <= Copies; copies++)
            {
                if (copies < 1_000 || copies > Copies - 5)
                {
                    Assert.Equal(sum, Addition<TElement>.Scale(value, copies));
                    Assert.Equal(sum + seven, RangeAddSumOperation<TElement>.ApplyUpdate(seven, value, copies));
                    Assert.Equal(ones, OperatorArithmetic<TElement>.FromInteger(copies));
                    Assert.Equal(-ones, OperatorArithmetic<TElement>.FromInteger(-copies));
                }

                sum += value;
                ones += TElement.One;
            }
        }
    }

    [Fact]
    public void Scale_ByZero_ReturnsIdentity() => Assert.Equal(Addition<int>.Identity, Addition<int>.Scale(SecondAddend, 0));
}
