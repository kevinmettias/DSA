using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Rings;

namespace DSAExperimentation.Tests.Operations.Monoids;

// Against the definition: the element combined one copy at a time.
public sealed partial class RepeatedCombinationTests
{
    [Fact]
    public void Of_EveryCountUpToAHundred_IsTheCopiesOneAtATime()
    {
        var text = string.Empty;
        var power = BigInteger.One;

        for (var count = 0; count <= 100; count++)
        {
            Assert.Equal(text, RepeatedCombination.Of<Concatenation, string>("ab", count));
            Assert.Equal(power, RepeatedCombination.Of<Multiplication<BigInteger>, BigInteger>(-3, count));

            text += "ab";
            power *= -3;
        }
    }

    // What IIntegerModule.Scale must equal, for the one type that knows a quicker way.
    [Fact]
    public void Of_CopiesUnderAddition_IsTheScaleOfTheIntegerModule()
    {
        foreach (var value in new[] { -7L, 0, 1, 12 })
        {
            foreach (var count in new[] { 0L, 1, 2, 3, 1_000, 1L << 40 })
            {
                Assert.Equal(Addition<long>.Scale(value, count), RepeatedCombination.Of<Addition<long>, long>(value, count));
            }
        }
    }

    // The operation is asked no more than twice for each binary digit, and never for a value the answer has no use for: the
    // square after the last digit would leave the type here, and 2^62 itself fits.
    [Fact]
    public void Of_AskingAsFewCombinationsAsItSays_MakesNoValueLargerThanTheAnswer()
    {
        Assert.Equal(1L << 62, RepeatedCombination.Of<MultiplicativeMonoid<CheckedInteger<long>, long>, long>(2, 62));

        for (var count = 1; count <= 4_096; count++)
        {
            var asked = new int[1];
            RepeatedCombination.Of(1L, count, 0L, new CountedSum(asked));

            Assert.InRange(asked[0], 1, (2 * BitOperations.Log2((uint)count)) + 1);
        }
    }

    [Fact]
    public void Of_ANegativeCount_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RepeatedCombination.Of<Addition<int>, int>(1, -1));

    private readonly struct CountedSum(int[] asked) : IBinaryOperation<long>
    {
        public long Combine(long left, long right)
        {
            asked[0]++;

            return left + right;
        }
    }
}
