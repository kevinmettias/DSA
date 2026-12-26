using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Values.Numbers.ExtendedReals;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Semirings;

// The semiring laws a path closure relies on, checked exhaustively over small value sets that include
// each semiring's Zero: Add a commutative monoid, Multiply a monoid, distribution on both sides and Zero
// annihilating. Min-plus is held to them with its saturating Zero (int.MaxValue) among the values, over
// two domains where they hold - small values whose sums never leave the type, and non-negative values
// up to the maximum, where saturation happens - and its limit is pinned where they do not: a negative
// operand at the type's edge breaks associativity (MinPlus' comment; the review of 2026-12-06).
//
// The floating witnesses are here on numbers whose sums and products are exact, which checks that they are the semiring
// they say. Such numbers cannot show what rounding does to a law; RoundedSemiringLawTests uses ones that do.
public sealed class SemiringLawTests
{
    private static readonly int[] IntValues = [-3, -1, 0, 1, 2, 5, int.MaxValue];
    private static readonly int[] NonNegativeThroughSaturation = [0, 1, 2, 5, int.MaxValue - 2, int.MaxValue - 1, int.MaxValue];
    private static readonly int[] CapacityValues = [int.MinValue, -2, 0, 1, 4, int.MaxValue];
    private static readonly bool[] BoolValues = [false, true];

    [Fact]
    public void MinPlus_SatisfiesTheLaws_WhereNoSumLeavesTheType() => AssertLaws<MinPlus<int>, int>(IntValues);

    // Sums past the maximum saturate to it whichever way they are grouped, so the laws survive saturation
    // over non-negative values.
    [Fact]
    public void MinPlus_SatisfiesTheLaws_OverNonNegativeValuesThroughSaturation() =>
        AssertLaws<MinPlus<int>, int>(NonNegativeThroughSaturation);

    // The stated limit, not a law: a negative operand at the type's edge. (M - 1) extended by 10 saturates
    // to M, which -10 cannot bring back, while extending by (10 extended by -10) leaves M - 1.
    [Fact]
    public void MinPlus_NegativeOperandAtTheTypesEdge_BreaksAssociativity()
    {
        const int nearMaximum = int.MaxValue - 1;

        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(MinPlus<int>.Multiply(nearMaximum, 10), -10));
        Assert.Equal(nearMaximum, MinPlus<int>.Multiply(nearMaximum, MinPlus<int>.Multiply(10, -10)));
    }

    [Fact]
    public void MaxMin_SatisfiesTheSemiringLaws() => AssertLaws<MaxMin<int>, int>(CapacityValues);

    // Dyadic probabilities, so every product is exact and associativity holds bit for bit.
    [Fact]
    public void MaxTimes_SatisfiesTheSemiringLaws() => AssertLaws<MaxTimes<double>, double>([0, 0.25, 0.5, 0.75, 1]);

    // Sums and products that leave the type wrap, which is arithmetic modulo 2^64 and keeps every law.
    [Fact]
    public void PlusTimes_SatisfiesTheSemiringLaws() =>
        AssertLaws<PlusTimes<long>, long>([-3, 0, 1, 2, 7, long.MaxValue, long.MinValue]);

    // Dyadic numbers again, whose sums and products are exact.
    [Fact]
    public void FloatingPlusTimes_SatisfiesTheLaws_WhereNothingIsRounded() =>
        AssertLaws<FloatingPlusTimes<double>, double>([-1.5, 0, 0.25, 1, 6]);

    [Fact]
    public void BooleanSemiring_SatisfiesTheSemiringLaws() => AssertLaws<BooleanSemiring, bool>(BoolValues);

    // Every ring is a semiring, and RingSemiring says so: the ring's addition chooses, its multiplication
    // extends, and its additive identity is the Zero that annihilates. Over exact fractions nothing
    // rounds, so a law that failed here would be the adapter's doing and not the arithmetic's.
    [Fact]
    public void RingSemiring_SatisfiesTheSemiringLaws() =>
        AssertLaws<RingSemiring<Rational, Rational>, Rational>(
            [new(-3, 2), Rational.Identity, new(1, 3), Rational.One, new(7, 5)]);

    // Distance-then-hops pairs over the product's carrier: both components finite, or the pair Zero. A
    // pair with exactly one Zero component is not an element - Multiply collapses it and never makes one.
    [Fact]
    public void LexicographicMinPlusPair_SatisfiesTheSemiringLaws()
    {
        int[] finite = [0, 1, 3, 7];
        (int First, int Second)[] pairs =
            [.. finite.SelectMany(first => finite.Select(second => (first, second))), (int.MaxValue, int.MaxValue)];

        AssertLaws<LexicographicProduct<MinPlus<int>, MinPlus<int>, int, int>, (int First, int Second)>(pairs);
    }

    [Fact]
    public void MinPlus_Multiply_SaturatesInsteadOfOverflowing()
    {
        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(int.MaxValue - 1, 2));
        // A sum past the minimum also reads as unreachable: the stated limit of MinPlus' comment.
        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(int.MinValue, -1));
        Assert.Equal(int.MaxValue, MinPlus<int>.Multiply(int.MaxValue, -5));
    }

    // The checked realization keeps the laws over the same small signed values min-plus keeps them on,
    // and over long values with the unreachable zero among them.
    [Fact]
    public void CheckedMinPlus_SatisfiesTheLaws_WhereEverySumFits()
    {
        AssertLaws<CheckedMinPlus<int>, int>(IntValues);
        AssertLaws<CheckedMinPlus<long>, long>([-1_000_000_000_000, -7, 0, 3, 1_000_000_000_000, long.MaxValue]);
    }

    // Where min-plus saturates, the checked one refuses: a finite sum past either end, or one landing on
    // the unreachable marker itself. Extending an unreachable distance stays unreachable.
    [Fact]
    public void CheckedMinPlus_RefusesAFiniteSumTheTypeCannotHold()
    {
        Assert.Throws<OverflowException>(() => CheckedMinPlus<int>.Multiply(int.MaxValue - 1, 10));
        Assert.Throws<OverflowException>(() => CheckedMinPlus<int>.Multiply(int.MaxValue - 1, 1));
        Assert.Throws<OverflowException>(() => CheckedMinPlus<int>.Multiply(int.MinValue, -1));
        Assert.Equal(int.MaxValue - 1, CheckedMinPlus<int>.Multiply(int.MaxValue - 2, 1));
        Assert.Equal(CheckedMinPlus<int>.Zero, CheckedMinPlus<int>.Multiply(CheckedMinPlus<int>.Zero, -5));
        Assert.Equal(CheckedMinPlus<int>.Zero, CheckedMinPlus<int>.Multiply(-5, CheckedMinPlus<int>.Zero));
    }

    // The review's counterexample under the checked realization: the grouping min-plus answers wrongly
    // throws instead, and the one that fits answers exactly.
    [Fact]
    public void CheckedMinPlus_TheReviewsCounterexample_RefusesRatherThanAnswersWrongly()
    {
        const int nearMaximum = int.MaxValue - 1;

        Assert.Throws<OverflowException>(() => CheckedMinPlus<int>.Multiply(CheckedMinPlus<int>.Multiply(nearMaximum, 10), -10));
        Assert.Equal(nearMaximum, CheckedMinPlus<int>.Multiply(nearMaximum, CheckedMinPlus<int>.Multiply(10, -10)));
    }

    // The longest paths. A sum below the minimum is "no way", as one past the maximum is in MinPlus; a sum above the maximum
    // is the best way there is, and cannot be called none.
    [Fact]
    public void MaxPlus_SatisfiesTheLaws_WhereEverySumFits()
    {
        AssertLaws<MaxPlus<int>, int>([int.MinValue, -1000, -7, 0, 3, 1000]);
        AssertLaws<MaxPlus<long>, long>([long.MinValue, -1_000_000_000_000, 0, 1_000_000_000_000]);
        AssertLaws<MaxPlus<int>, int>([int.MinValue, int.MinValue + 1, -1_500_000_000, -1, 0]);
    }

    [Fact]
    public void MaxPlus_Multiply_TellsTheTwoEndsOfTheTypeApart()
    {
        Assert.Equal(MaxPlus<int>.Zero, MaxPlus<int>.Multiply(int.MinValue + 1, -10));
        Assert.Equal(MaxPlus<int>.Zero, MaxPlus<int>.Multiply(MaxPlus<int>.Zero, 5));
        Assert.Equal(MaxPlus<int>.Zero, MaxPlus<int>.Multiply(5, MaxPlus<int>.Zero));
        Assert.Throws<OverflowException>(() => MaxPlus<int>.Multiply(int.MaxValue - 1, 10));
    }

    // The floating realization over values whose every sum is exact (integers and dyadic fractions),
    // negative ones among them, with its infinite zero.
    [Fact]
    public void FloatingMinPlus_SatisfiesTheLaws_WhereEverySumIsExact() =>
        AssertLaws<FloatingMinPlus<double>, double>([-3, -0.5, 0, 1, 2.25, 7, double.PositiveInfinity]);

    // The floating realization's zero is the infinity an overflowing sum becomes: unreachability has one value.
    [Fact]
    public void FloatingMinPlus_SumPastTheMaximum_IsItsOneZero()
    {
        Assert.Equal(FloatingMinPlus<double>.Zero, FloatingMinPlus<double>.Multiply(1e308, 1e308));
        Assert.Equal(FloatingMinPlus<double>.Zero, FloatingMinPlus<double>.Multiply(double.PositiveInfinity, -5));
        Assert.Equal(double.MaxValue, FloatingMinPlus<double>.Multiply(double.MaxValue, 0));
        Assert.Equal(FloatingMinPlus<float>.Zero, FloatingMinPlus<float>.Multiply(float.MaxValue, float.MaxValue));
    }

    // The domain is closed (the review of cc92615f): two finite negative operands whose sum would overflow
    // to negative infinity are refused, as an -∞ operand is, while a large negative sum that still fits is
    // answered.
    [Fact]
    public void FloatingMinPlus_DownwardOverflow_IsRefused()
    {
        Assert.Throws<OverflowException>(() => FloatingMinPlus<double>.Multiply(-1e308, -1e308));
        Assert.Throws<OverflowException>(() => FloatingMinPlus<float>.Multiply(float.MinValue, float.MinValue));
        Assert.Throws<OverflowException>(() => FloatingMinPlus<double>.Multiply(double.NegativeInfinity, 1));
        Assert.True(double.IsFinite(FloatingMinPlus<double>.Multiply(-1e308, -1e307)));
        Assert.Equal(double.MinValue, FloatingMinPlus<double>.Multiply(double.MinValue, 0));
    }

    // The exact realization over small integers with both infinities, and over BigInteger at magnitudes
    // past every fixed-width type, where no sum is refused.
    [Fact]
    public void ExtendedMinPlus_SatisfiesTheLaws_IncludingBothInfinities()
    {
        AssertLaws<ExtendedMinPlus<int>, AffinelyExtendedReal<int>>(Extended(-3, -1, 0, 2, 5));

        var large = BigInteger.Pow(10, 30);
        AssertLaws<ExtendedMinPlus<BigInteger>, AffinelyExtendedReal<BigInteger>>(Extended(-large, -7, 0, 3, large));
    }

    // No value of the number type is reserved: a path as long as the type's maximum is a real distance,
    // where MinPlus reads it as unreachable and CheckedMinPlus refuses it. A sum past either end throws.
    [Fact]
    public void ExtendedMinPlus_TheTypesMaximum_IsARealDistance()
    {
        var maximum = ExtendedMinPlus<int>.Multiply(new(int.MaxValue - 1), new(1));

        Assert.Equal(new AffinelyExtendedReal<int>(int.MaxValue), maximum);
        Assert.NotEqual(ExtendedMinPlus<int>.Zero, maximum);
        Assert.Equal(MinPlus<int>.Zero, MinPlus<int>.Multiply(int.MaxValue - 1, 1));
        Assert.Throws<OverflowException>(() => CheckedMinPlus<int>.Multiply(int.MaxValue - 1, 1));
        Assert.Throws<OverflowException>(() => ExtendedMinPlus<int>.Multiply(new(int.MaxValue), new(1)));
        Assert.Throws<OverflowException>(() => ExtendedMinPlus<int>.Multiply(new(int.MinValue), new(-1)));
    }

    // +∞ extends to +∞ even by -∞, which keeps Zero annihilating; -∞ extends every other value to -∞.
    [Fact]
    public void ExtendedMinPlus_Infinities_FollowUpperAddition()
    {
        var positive = AffinelyExtendedReal<int>.PositiveInfinity;
        var negative = AffinelyExtendedReal<int>.NegativeInfinity;

        Assert.Equal(positive, ExtendedMinPlus<int>.Multiply(positive, negative));
        Assert.Equal(positive, ExtendedMinPlus<int>.Multiply(negative, positive));
        Assert.Equal(negative, ExtendedMinPlus<int>.Multiply(negative, new(int.MaxValue)));
        Assert.Equal(negative, ExtendedMinPlus<int>.Multiply(negative, negative));
        Assert.Equal(negative, ExtendedMinPlus<int>.Add(negative, new(int.MinValue)));
    }

    // The review's counterexample under the exact realization: the grouping min-plus answers wrongly
    // throws, the one that fits answers exactly.
    [Fact]
    public void ExtendedMinPlus_TheReviewsCounterexample_RefusesRatherThanAnswersWrongly()
    {
        AffinelyExtendedReal<int> nearMaximum = new(int.MaxValue - 1);

        Assert.Throws<OverflowException>(() =>
            ExtendedMinPlus<int>.Multiply(ExtendedMinPlus<int>.Multiply(nearMaximum, new(10)), new(-10)));
        Assert.Equal(nearMaximum, ExtendedMinPlus<int>.Multiply(nearMaximum, ExtendedMinPlus<int>.Multiply(new(10), new(-10))));
    }

    private static AffinelyExtendedReal<TNumber>[] Extended<TNumber>(params TNumber[] finite)
        where TNumber : INumber<TNumber>
        =>
        [
            AffinelyExtendedReal<TNumber>.NegativeInfinity,
            .. finite.Select(value => new AffinelyExtendedReal<TNumber>(value)),
            AffinelyExtendedReal<TNumber>.PositiveInfinity,
        ];

    // Exact laws against approximate ones (the review of cc92615f, item 6), over random doubles rather
    // than exact-sum samples: the minimum's laws, the identities, the zero's absorption and both
    // distributive laws hold exactly, because rounding is monotone and Add only selects; Multiply's
    // associativity holds only up to rounding - within a few units in the last place of the sum's scale -
    // and the test states which is which by asserting each the way it holds.
    [Fact]
    public void FloatingMinPlus_OverRandomDoubles_KeepsEachLawExactlyOrUpToRounding()
    {
        var random = new Random(2026);
        var associativityMissedExactly = 0;

        for (var trial = 0; trial < 20_000; trial++)
        {
            double Draw() => (random.NextDouble() - 0.5) * 2e6;
            var (a, b, c) = (Draw(), Draw(), Draw());

            Assert.Equal(FloatingMinPlus<double>.Add(a, b), FloatingMinPlus<double>.Add(b, a));
            Assert.Equal(FloatingMinPlus<double>.Add(FloatingMinPlus<double>.Add(a, b), c), FloatingMinPlus<double>.Add(a, FloatingMinPlus<double>.Add(b, c)));
            Assert.Equal(a, FloatingMinPlus<double>.Multiply(a, FloatingMinPlus<double>.One));
            Assert.Equal(FloatingMinPlus<double>.Zero, FloatingMinPlus<double>.Multiply(a, FloatingMinPlus<double>.Zero));
            Assert.Equal(
                FloatingMinPlus<double>.Multiply(a, FloatingMinPlus<double>.Add(b, c)),
                FloatingMinPlus<double>.Add(FloatingMinPlus<double>.Multiply(a, b), FloatingMinPlus<double>.Multiply(a, c)));
            Assert.Equal(
                FloatingMinPlus<double>.Multiply(FloatingMinPlus<double>.Add(a, b), c),
                FloatingMinPlus<double>.Add(FloatingMinPlus<double>.Multiply(a, c), FloatingMinPlus<double>.Multiply(b, c)));

            var left = FloatingMinPlus<double>.Multiply(FloatingMinPlus<double>.Multiply(a, b), c);
            var right = FloatingMinPlus<double>.Multiply(a, FloatingMinPlus<double>.Multiply(b, c));
            var scale = Math.Max(Math.Abs(a) + Math.Abs(b) + Math.Abs(c), 1);

            var unitInTheLastPlace = Math.BitIncrement(scale) - scale;

            Assert.True(Math.Abs(left - right) <= 4 * unitInTheLastPlace);
            associativityMissedExactly += left == right ? 0 : 1;
        }

        Assert.True(associativityMissedExactly > 0, "random doubles should show associativity holding only up to rounding");
    }

    // The law that the interface adds holds for each semiring that claims it, and PlusTimes, which does not keep it, does not claim it.
    [Fact]
    public void Add_OfEveryIdempotentSemiring_LeavesAValueAddedToItself()
    {
        AssertIdempotent<MinPlus<int>, int>(IntValues);
        AssertIdempotent<CheckedMinPlus<int>, int>(NonNegativeThroughSaturation);
        AssertIdempotent<FloatingMinPlus<double>, double>([-1.5, 0, 0.1, double.PositiveInfinity]);
        AssertIdempotent<MaxMin<int>, int>(CapacityValues);
        AssertIdempotent<MaxTimes<double>, double>([0, 0.1, 1]);
        AssertIdempotent<BooleanSemiring, bool>(BoolValues);

        Assert.False(typeof(IIdempotentSemiring<long>).IsAssignableFrom(typeof(PlusTimes<long>)));
        Assert.Equal(2, PlusTimes<long>.Add(1, 1));
    }

    // What a search may conclude rests on this number, so each witness's is pinned: 2^-53 for one rounded double, 2^-24
    // for one rounded float.
    [Fact]
    public void MultiplyRoundoff_IsZeroExactlyWhereExtendingIsExact()
    {
        var oneRounding = Math.ScaleB(1, -53);
        var oneFloatRounding = Math.ScaleB(1, -24);

        Assert.Equal(0, RoundoffOf<MinPlus<int>, int>());
        Assert.Equal(0, RoundoffOf<CheckedMinPlus<int>, int>());
        Assert.Equal(0, RoundoffOf<ExtendedMinPlus<int>, AffinelyExtendedReal<int>>());
        Assert.Equal(0, RoundoffOf<MaxMin<double>, double>());
        Assert.Equal(0, RoundoffOf<BooleanSemiring, bool>());
        Assert.Equal(oneRounding, RoundoffOf<FloatingMinPlus<double>, double>());
        Assert.Equal(oneRounding, RoundoffOf<MaxTimes<double>, double>());
        Assert.Equal(oneFloatRounding, RoundoffOf<FloatingMinPlus<float>, float>());
        Assert.Equal(oneFloatRounding, RoundoffOf<MaxTimes<float>, float>());
        Assert.Equal(oneRounding, RoundoffOf<LexicographicProduct<MinPlus<int>, FloatingMinPlus<double>, int, double>, (int, double)>());
        Assert.Equal(0, RoundoffOf<LexicographicProduct<MinPlus<int>, MinPlus<int>, int, int>, (int, int)>());
    }

    // The law that the interface adds, on every value of the type's edge too: a sum that is not Zero was not saturated.
    [Fact]
    public void Multiply_OfEveryCancellativeSemiring_KeepsDifferentValuesDifferent()
    {
        int[] throughBothEdges = [int.MinValue, int.MinValue + 1, -10, -1, 0, 1, 10, int.MaxValue - 1, int.MaxValue];

        AssertCancellative<MinPlus<int>, int>(throughBothEdges);
        AssertCancellative<CheckedMinPlus<int>, int>(IntValues);
        AssertCancellative<BooleanSemiring, bool>(BoolValues);
    }

    // Both are exact, and in both a step can make two different values equal, so neither can decide first in a product:
    // of the pairs (3, 5) and (2, 1) the first is chosen, and after a step (1, 1) the one that was dropped is better.
    [Fact]
    public void LexicographicProduct_WhoseFirstComponentForgetsADifference_DoesNotCompile()
    {
        var infinity = AffinelyExtendedReal<int>.NegativeInfinity;

        Assert.Equal(MaxMin<int>.Multiply(3, 1), MaxMin<int>.Multiply(2, 1));
        Assert.Equal(ExtendedMinPlus<int>.Multiply(new(1), infinity), ExtendedMinPlus<int>.Multiply(new(2), infinity));

        Assert.Throws<ArgumentException>(() =>
            typeof(LexicographicProduct<,,,>).MakeGenericType(typeof(MaxMin<int>), typeof(MinPlus<int>), typeof(int), typeof(int)));
        Assert.Throws<ArgumentException>(() =>
            typeof(LexicographicProduct<,,,>).MakeGenericType(
                typeof(ExtendedMinPlus<int>), typeof(MinPlus<int>), typeof(AffinelyExtendedReal<int>), typeof(int)));
    }

    // The stated limit, not a law: where the second component's sum leaves the type it becomes Zero, and takes the
    // chosen pair with it although the other pair still has a value. The checked semiring refuses that sum.
    [Fact]
    public void LexicographicProduct_WhoseSecondComponentSaturates_LosesTheChosenPair()
    {
        const int nearMaximum = int.MaxValue - 1;

        Assert.Equal((int.MaxValue, int.MaxValue), ChosenThenExtended<MinPlus<int>>((1, nearMaximum), (2, 1), (0, 5)));
        Assert.Equal((2, 6), ExtendedThenChosen<MinPlus<int>>((1, nearMaximum), (2, 1), (0, 5)));
        Assert.Throws<OverflowException>(() => ChosenThenExtended<CheckedMinPlus<int>>((1, nearMaximum), (2, 1), (0, 5)));
    }

    // The product needs to know that two paths tie, and over doubles paths of 1 + 1e-17 and 1 + 2e-17 tie although the
    // first is shorter. The second component would then decide, and could pick the longer one.
    [Fact]
    public void LexicographicProduct_WhoseFirstComponentRounds_DoesNotCompile()
    {
        Assert.Equal(FloatingMinPlus<double>.Multiply(1, 1e-17), FloatingMinPlus<double>.Multiply(1, 2e-17));

        Assert.Throws<ArgumentException>(() =>
            typeof(LexicographicProduct<,,,>).MakeGenericType(typeof(FloatingMinPlus<double>), typeof(MinPlus<int>), typeof(double), typeof(int)));
        Assert.NotNull(
            typeof(LexicographicProduct<,,,>).MakeGenericType(typeof(MinPlus<int>), typeof(FloatingMinPlus<double>), typeof(int), typeof(double)));
    }

    private static double RoundoffOf<TSemiring, Element>()
        where TSemiring : struct, IIdempotentSemiring<Element> => TSemiring.MultiplyRoundoff;

    private static (int First, int Second) ChosenThenExtended<TSecond>((int First, int Second) left, (int First, int Second) right, (int First, int Second) step)
        where TSecond : struct, ISelectiveSemiring<int> =>
        LexicographicProduct<MinPlus<int>, TSecond, int, int>.Multiply(
            LexicographicProduct<MinPlus<int>, TSecond, int, int>.Add(left, right), step);

    private static (int First, int Second) ExtendedThenChosen<TSecond>((int First, int Second) left, (int First, int Second) right, (int First, int Second) step)
        where TSecond : struct, ISelectiveSemiring<int> =>
        LexicographicProduct<MinPlus<int>, TSecond, int, int>.Add(
            LexicographicProduct<MinPlus<int>, TSecond, int, int>.Multiply(left, step),
            LexicographicProduct<MinPlus<int>, TSecond, int, int>.Multiply(right, step));

    // For values a and b that differ, and any step: the results differ, or both are Zero, whichever side the step is on.
    private static void AssertCancellative<TSemiring, Element>(Element[] values)
        where TSemiring : struct, ICancellativeSemiring<Element>
    {
        foreach (var a in values)
        {
            foreach (var b in values.Where(other => !EqualityComparer<Element>.Default.Equals(a, other)))
            {
                Assert.All(values, step =>
                {
                    AssertDifferentOrZero(TSemiring.Multiply(a, step), TSemiring.Multiply(b, step));
                    AssertDifferentOrZero(TSemiring.Multiply(step, a), TSemiring.Multiply(step, b));
                });
            }
        }

        static void AssertDifferentOrZero(Element left, Element right) =>
            Assert.False(EqualityComparer<Element>.Default.Equals(left, right) && !EqualityComparer<Element>.Default.Equals(left, TSemiring.Zero));
    }

    private static void AssertIdempotent<TSemiring, Element>(Element[] values)
        where TSemiring : struct, IIdempotentSemiring<Element> =>
        Assert.All(values, value => Assert.Equal(value, TSemiring.Add(value, value)));

    // The laws themselves, for a witness that claims them and for one that rounds, on values where nothing is rounded.
    private static void AssertLaws<TSemiring, Element>(Element[] values)
        where TSemiring : struct, ISemiringOperations<Element>
    {
        foreach (var a in values)
        {
            Assert.Equal(a, TSemiring.Add(a, TSemiring.Zero));
            Assert.Equal(a, TSemiring.Multiply(a, TSemiring.One));
            Assert.Equal(a, TSemiring.Multiply(TSemiring.One, a));
            Assert.Equal(TSemiring.Zero, TSemiring.Multiply(a, TSemiring.Zero));
            Assert.Equal(TSemiring.Zero, TSemiring.Multiply(TSemiring.Zero, a));

            foreach (var b in values)
            {
                Assert.Equal(TSemiring.Add(a, b), TSemiring.Add(b, a));

                foreach (var c in values)
                {
                    Assert.Equal(TSemiring.Add(TSemiring.Add(a, b), c), TSemiring.Add(a, TSemiring.Add(b, c)));
                    Assert.Equal(TSemiring.Multiply(TSemiring.Multiply(a, b), c), TSemiring.Multiply(a, TSemiring.Multiply(b, c)));
                    Assert.Equal(
                        TSemiring.Multiply(a, TSemiring.Add(b, c)),
                        TSemiring.Add(TSemiring.Multiply(a, b), TSemiring.Multiply(a, c)));
                    Assert.Equal(
                        TSemiring.Multiply(TSemiring.Add(a, b), c),
                        TSemiring.Add(TSemiring.Multiply(a, c), TSemiring.Multiply(b, c)));
                }
            }
        }
    }
}
