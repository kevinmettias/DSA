using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Operations.Rings;
using DSAExperimentation.Values.Numbers.Fractions;
using DSAExperimentation.Values.Numbers.Integers.Words;
using Small = DSAExperimentation.Values.Numbers.Fractions.Fraction<DSAExperimentation.Operations.Rings.CheckedInteger<sbyte>, sbyte>;
using Words = DSAExperimentation.Values.Numbers.Integers.Words.WordInteger<DSAExperimentation.Values.Numbers.Integers.Words.ArrayWords>;

namespace DSAExperimentation.Tests.Values.Numbers.Fractions;

// Fractions over any integer against Rational, the version written over BigInteger. The 8-bit integers have few enough
// pairs to try all of them, the smallest value included, whose opposite does not fit: each fraction is the right one in
// lowest terms, or its lowest terms do not fit and it is refused.
public sealed partial class FractionTests
{
    private const int Seed = 2026;

    [Fact]
    public void Constructor_OnEveryPairOfBytes_IsRightOrRefused()
    {
        var (made, refused) = (0, 0);

        for (var numerator = sbyte.MinValue; ; numerator++)
        {
            for (var denominator = sbyte.MinValue; ; denominator++)
            {
                if (denominator != 0)
                {
                    var exact = new Rational(numerator, denominator);
                    var (top, bottom) = (numerator, denominator);

                    if (Fits(exact))
                    {
                        AssertIs(exact, new Small(top, bottom));
                        made++;
                    }
                    else
                    {
                        Assert.Throws<OverflowException>(() => new Small(top, bottom));
                        refused++;
                    }
                }

                if (denominator == sbyte.MaxValue)
                {
                    break;
                }
            }

            if (numerator == sbyte.MaxValue)
            {
                break;
            }
        }

        // 128 is the one size that does not fit: over −1 and −3, −5, … −127 as a numerator, and under every odd one.
        Assert.Equal(65_280, made + refused);
        Assert.Equal(64 + 128, refused);
    }

    // Every pair of the fractions with parts up to 12, and pairs drawn from all of them.
    [Fact]
    public void Arithmetic_OverBytes_IsRightOrRefused()
    {
        var few = Pairs(12).ToList();
        var many = Pairs(sbyte.MaxValue).ToList();
        var random = new Random(Seed);

        foreach (var left in few)
        {
            Assert.All(few, right => AssertArithmetic(left, right));
        }

        for (var trial = 0; trial < 50_000; trial++)
        {
            AssertArithmetic(many[random.Next(many.Count)], many[random.Next(many.Count)]);
        }
    }

    // A product is refused only when it does not fit. Multiplied first and reduced afterwards, 100/99 · 99/100 would leave the type.
    [Fact]
    public void Multiply_TakesSharedFactorsOutFirst() =>
        Assert.Equal(Small.One, Small.Multiply(new(100, 99), new(99, 100)));

    // Across, 126 · 126 and 125 · 127 would both leave the type, and they differ by 1.
    [Fact]
    public void CompareTo_OfNumbersNextToEachOther_NeverLeavesTheType()
    {
        Assert.True(new Small(125, 126).CompareTo(new(126, 127)) < 0);
        Assert.True(new Small(-125, 126).CompareTo(new(-126, 127)) > 0);
        Assert.Equal(0, new Small(-128, 3).CompareTo(new(-128, 3)));
    }

    [Fact]
    public void Arithmetic_OverEveryInteger_IsThatOfRational()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < 2_000; trial++)
        {
            var (a, b, c, d) = (Draw(random), Draw(random) | 1, Draw(random), Draw(random) | 1);

            AssertAgrees<CheckedInteger<BigInteger>, BigInteger>(a, b, c, d, value => value, value => value);
            AssertAgrees<Words, Words>(a, b, c, d, WordIntegers.Of<ArrayWords>, WordIntegers.ValueOf);
        }
    }

    [Fact]
    public void Default_IsZeroOverOne()
    {
        Assert.Equal(new(0, 5), default(Small));
        Assert.Equal((0, 1), (default(Small).Numerator, default(Small).Denominator));
        Assert.Equal(Small.Identity, default);
    }

    [Fact]
    public void ToString_WritesAWholeNumberWithoutADenominator() =>
        Assert.Equal(("-3/2", "4"), (new Small(6, -4).ToString(), new Small(8, 2).ToString()));

    [Fact]
    public void DivisionByZero_IsRefused()
    {
        Assert.Throws<DivideByZeroException>(() => new Small(1, 0));
        Assert.Throws<DivideByZeroException>(() => Small.MultiplicativeInverse(Small.Identity));
    }

    private static void AssertArithmetic(Rational left, Rational right)
    {
        var (first, second) = (Of(left), Of(right));

        AssertRightOrRefused(left * right, () => Small.Multiply(first, second), mayBeRefused: false);
        AssertRightOrRefused(-left, () => Small.Invert(first), mayBeRefused: false);
        Assert.Equal(left.CompareTo(right), first.CompareTo(second));

        // A sum is first a numerator over the least common denominator, and that numerator may not fit where the sum does.
        AssertRightOrRefused(left + right, () => Small.Combine(first, second), mayBeRefused: true);

        if (left.Sign != 0)
        {
            AssertRightOrRefused(Rational.MultiplicativeInverse(left), () => Small.MultiplicativeInverse(first), mayBeRefused: false);
        }
    }

    private static void AssertRightOrRefused(Rational exact, Func<Small> compute, bool mayBeRefused)
    {
        if (Record.Exception(() => AssertIs(exact, compute())) is not { } refusal)
        {
            return;
        }

        Assert.IsType<OverflowException>(refusal);
        Assert.True(mayBeRefused || !Fits(exact), $"{exact} fits and was refused.");
    }

    private static void AssertAgrees<TInteger, Integer>(
        BigInteger a, BigInteger b, BigInteger c, BigInteger d, Func<BigInteger, Integer> make, Func<Integer, BigInteger> read)
        where TInteger : struct, IEuclideanRing<Integer>, DSAExperimentation.Domain.Mathematics.Relation.ITotalOrder<Integer>
    {
        var (left, right) = (new Rational(a, b), new Rational(c, d));
        Fraction<TInteger, Integer> first = new(make(a), make(b)), second = new(make(c), make(d));

        Assert.Equal(left, ValueOf(first));
        Assert.Equal(left + right, ValueOf(Fraction<TInteger, Integer>.Combine(first, second)));
        Assert.Equal(left * right, ValueOf(Fraction<TInteger, Integer>.Multiply(first, second)));
        Assert.Equal(-left, ValueOf(Fraction<TInteger, Integer>.Invert(first)));
        Assert.Equal(left.CompareTo(right), first.CompareTo(second));

        Rational ValueOf(Fraction<TInteger, Integer> fraction)
        {
            var value = new Rational(read(fraction.Numerator), read(fraction.Denominator));
            Assert.Equal((value.Numerator, value.Denominator), (read(fraction.Numerator), read(fraction.Denominator)));

            return value;
        }
    }

    private static void AssertIs(Rational exact, Small fraction) =>
        Assert.Equal((exact.Numerator, exact.Denominator), (fraction.Numerator, fraction.Denominator));

    private static bool Fits(Rational value) =>
        value.Numerator >= sbyte.MinValue && value.Numerator <= sbyte.MaxValue && value.Denominator <= sbyte.MaxValue;

    private static Small Of(Rational value) => new((sbyte)value.Numerator, (sbyte)value.Denominator);

    private static IEnumerable<Rational> Pairs(int most) =>
        Enumerable.Range(-most - 1, (2 * most) + 2)
            .SelectMany(numerator => Enumerable.Range(1, most).Select(denominator => new Rational(numerator, denominator)))
            .Distinct();

    // Up to 96 bits, and often with a common factor.
    private static BigInteger Draw(Random random) =>
        (BigInteger)random.NextInt64(long.MinValue / 2, long.MaxValue / 2) * (random.Next(1 << 30) + 1) >> random.Next(96);
}
