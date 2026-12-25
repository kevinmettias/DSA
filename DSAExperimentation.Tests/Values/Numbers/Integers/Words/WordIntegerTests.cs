using System.Numerics;
using DSAExperimentation.Values.Numbers.Integers.Words;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.Words;

// The integer built from words against BigInteger, which shares no code with it: on every pair of numbers near a power of
// the word size, where a carry or a borrow runs through whole words, and on generated ones. Words of all zeros and all ones
// are drawn often, because they are what makes a guessed quotient word wrong.
public sealed partial class WordIntegerTests
{
    private const int WordBits = 32;
    private const int FourWordBits = 4 * WordBits;
    private const int Seed = 2026;

    private static readonly BigInteger Limit = BigInteger.One << FourWordBits;

    // 0, and every power of 2^32 up to the fifth with the three numbers on each side of it, of both signs.
    private static readonly BigInteger[] AroundTheBoundaries =
    [
        .. Enumerable.Range(0, 6)
            .SelectMany(words => Enumerable.Range(-3, 7).Select(offset => (BigInteger.One << (words * WordBits)) + offset))
            .SelectMany(value => new[] { value, -value })
            .Distinct(),
    ];

    [Fact]
    public void Arithmetic_AroundEveryWordBoundary_IsThatOfBigInteger()
    {
        foreach (var left in AroundTheBoundaries)
        {
            foreach (var right in AroundTheBoundaries)
            {
                AssertAgrees<ArrayWords>(left, right);
            }
        }
    }

    [Fact]
    public void Arithmetic_OnGeneratedNumbers_IsThatOfBigInteger()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < 20_000; trial++)
        {
            AssertAgrees<ArrayWords>(Draw(random, 9), Draw(random, 6));
        }
    }

    // In four words every answer is the right one or is refused, and refused only when it needs more.
    [Fact]
    public void Arithmetic_InFourWords_IsRightOrRefused()
    {
        foreach (var left in AroundTheBoundaries.Where(FitsFourWords))
        {
            foreach (var right in AroundTheBoundaries.Where(FitsFourWords))
            {
                AssertRightOrRefused(left + right, () => WordInteger<FourWords>.Combine(Small(left), Small(right)));
                AssertRightOrRefused(left * right, () => WordInteger<FourWords>.Multiply(Small(left), Small(right)));
            }
        }

        var random = new Random(Seed);

        for (var trial = 0; trial < 5_000; trial++)
        {
            AssertDivides<FourWords>(Draw(random, 4), Draw(random, 4));
        }
    }

    // Two divisions in which the guessed word is one too large although the next word did not show it, so the divisor has to
    // be added back (Warren, Hacker's Delight, the tests of divmnu).
    [Theory]
    [InlineData("800000000000000000000003", "200000000000000000000001")]
    [InlineData("7fff000080000000000000000000", "800000000000000000000001")]
    public void DivideWithRemainder_WhereTheDivisorIsAddedBack_IsRight(string dividend, string divisor) =>
        AssertDivides<ArrayWords>(FromHex(dividend), FromHex(divisor));

    [Fact]
    public void DivideWithRemainder_ByZero_IsRefused() =>
        Assert.Throws<DivideByZeroException>(() => WordInteger<ArrayWords>.DivideWithRemainder(5, 0));

    // Longer than the words kept on the stack, on both sides of a division.
    [Fact]
    public void Arithmetic_OnNumbersOfHundredsOfWords_IsThatOfBigInteger()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < 20; trial++)
        {
            AssertAgrees<ArrayWords>(Draw(random, 300), Draw(random, 150));
        }
    }

    [Fact]
    public void Sign_AndEquals_KnowOneZero()
    {
        var zero = WordInteger<ArrayWords>.FromWords([0, 0], isNegative: true);

        Assert.Equal(0, zero.Sign);
        Assert.Equal(default, zero);
        Assert.Equal(WordInteger<ArrayWords>.Identity, WordInteger<ArrayWords>.Invert(zero));
        Assert.Equal(default(WordInteger<ArrayWords>).GetHashCode(), zero.GetHashCode());
        Assert.Equal((-1, 1), (((WordInteger<ArrayWords>)(-7)).Sign, WordInteger<ArrayWords>.One.Sign));
    }

    [Fact]
    public void Conversion_OfEveryKindOfLong_KeepsTheValue() =>
        Assert.All(
            new[] { 0, 1, -1, int.MaxValue, uint.MaxValue, 1L << WordBits, -(1L << WordBits), long.MaxValue, long.MinValue },
            value => Assert.Equal(value, WordIntegers.ValueOf<ArrayWords>(value)));

    [Fact]
    public void ToString_WritesWhatBigIntegerWrites()
    {
        Assert.All(AroundTheBoundaries, value => Assert.Equal(value.ToString(), WordIntegers.Of<ArrayWords>(value).ToString()));
        Assert.Equal("1000000000000000000", ((WordInteger<ArrayWords>)1_000_000_000_000_000_000).ToString());
    }

    private static void AssertAgrees<TWords>(BigInteger left, BigInteger right)
        where TWords : struct, IWordSequence<TWords>
    {
        var (first, second) = (WordIntegers.Of<TWords>(left), WordIntegers.Of<TWords>(right));

        AssertIs(left + right, WordInteger<TWords>.Combine(first, second));
        AssertIs(left * right, WordInteger<TWords>.Multiply(first, second));
        AssertIs(-left, WordInteger<TWords>.Invert(first));
        Assert.Equal(left.CompareTo(right), Math.Sign(first.CompareTo(second)));
        Assert.Equal(left <= right, WordInteger<TWords>.LessThanOrEqual(first, second));
        Assert.Equal(left == right, first.Equals(second));
        AssertDivides<TWords>(left, right);
    }

    private static void AssertDivides<TWords>(BigInteger dividend, BigInteger divisor)
        where TWords : struct, IWordSequence<TWords>
    {
        if (divisor.IsZero)
        {
            return;
        }

        var (quotient, remainder) = WordInteger<TWords>.DivideWithRemainder(WordIntegers.Of<TWords>(dividend), WordIntegers.Of<TWords>(divisor));

        AssertIs(BigInteger.Divide(dividend, divisor), quotient);
        AssertIs(BigInteger.Remainder(dividend, divisor), remainder);
    }

    private static void AssertRightOrRefused(BigInteger exact, Func<WordInteger<FourWords>> compute)
    {
        if (FitsFourWords(exact))
        {
            AssertIs(exact, compute());
        }
        else
        {
            Assert.Throws<OverflowException>(() => compute());
        }
    }

    // The value, written in the one way a number is written: no zeros at the high end.
    private static void AssertIs<TWords>(BigInteger exact, WordInteger<TWords> number)
        where TWords : struct, IWordSequence<TWords>
    {
        Assert.Equal(exact, WordIntegers.ValueOf(number));
        Assert.True(number.Words.Length == 0 || number.Words.Get(number.Words.Length - 1) != 0, $"{exact} is written with a zero at the high end.");
    }

    private static WordInteger<FourWords> Small(BigInteger value) => WordIntegers.Of<FourWords>(value);

    private static bool FitsFourWords(BigInteger value) => BigInteger.Abs(value) < Limit;

    private static BigInteger FromHex(string digits) => BigInteger.Parse($"0{digits}", System.Globalization.NumberStyles.HexNumber);

    private static BigInteger Draw(Random random, int mostWords)
    {
        var size = BigInteger.Zero;

        for (var word = random.Next(0, mostWords + 1); word > 0; word--)
        {
            size = (size << WordBits) | DrawWord(random);
        }

        return random.Next(2) == 0 ? size : -size;
    }

    private static uint DrawWord(Random random) => random.Next(5) switch
    {
        0 => 0,
        1 => uint.MaxValue,
        2 => 1u << random.Next(WordBits),
        _ => (uint)random.NextInt64(1L << WordBits),
    };
}
