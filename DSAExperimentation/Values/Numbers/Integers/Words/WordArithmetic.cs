using System.Numerics;

namespace DSAExperimentation.Values.Numbers.Integers.Words;

// The arithmetic taught in school, in base 2^32: sizes only, no signs, lowest word first. Each step works on 64 bits, which
// hold the product of two words with two more words added to it, so a carry is always one word. The caller gives the span
// for the result, which may come out with zeros at the high end.
/// <summary>Arithmetic on the sizes of integers, one machine word at a time.</summary>
internal static class WordArithmetic
{
    private const int WordBits = 32;
    private const ulong Base = 1UL << WordBits;

    /// <summary>The words up to the highest one that is not 0.</summary>
    public static ReadOnlySpan<uint> WithoutLeadingZeros(ReadOnlySpan<uint> words) => words[..(words.LastIndexOfAnyExcept(0u) + 1)];

    /// <summary>Compares two sizes without leading zeros: negative, 0 or positive as the first is smaller, equal or larger.</summary>
    public static int Compare<TWords>(in TWords left, in TWords right)
        where TWords : struct, IWordSequence<TWords>
    {
        if (left.Length != right.Length)
        {
            return left.Length.CompareTo(right.Length);
        }

        for (var index = left.Length - 1; index >= 0; index--)
        {
            if (left.Get(index) != right.Get(index))
            {
                return left.Get(index).CompareTo(right.Get(index));
            }
        }

        return 0;
    }

    /// <summary>Adds two sizes into a span one word longer than the longer of them.</summary>
    public static void Add<TWords>(in TWords longer, in TWords shorter, Span<uint> sum)
        where TWords : struct, IWordSequence<TWords>
    {
        var carry = 0UL;

        for (var index = 0; index < longer.Length; index++)
        {
            carry += (ulong)longer.Get(index) + (index < shorter.Length ? shorter.Get(index) : 0u);
            sum[index] = (uint)carry;
            carry >>= WordBits;
        }

        sum[longer.Length] = (uint)carry;
    }

    /// <summary>Subtracts a size from one that is at least as large, into a span as long as the larger.</summary>
    public static void Subtract<TWords>(in TWords larger, in TWords smaller, Span<uint> difference)
        where TWords : struct, IWordSequence<TWords>
    {
        var borrow = 0UL;

        for (var index = 0; index < larger.Length; index++)
        {
            var taken = (index < smaller.Length ? smaller.Get(index) : 0u) + borrow;
            var word = larger.Get(index);
            difference[index] = (uint)(word - taken);
            borrow = word < taken ? 1UL : 0UL;
        }
    }

    /// <summary>Multiplies two sizes into a span as long as both together, which holds zeros.</summary>
    public static void Multiply<TWords>(in TWords left, in TWords right, Span<uint> product)
        where TWords : struct, IWordSequence<TWords>
    {
        for (var row = 0; row < left.Length; row++)
        {
            var factor = (ulong)left.Get(row);
            var carry = 0UL;

            for (var column = 0; column < right.Length; column++)
            {
                carry += (factor * right.Get(column)) + product[row + column];
                product[row + column] = (uint)carry;
                carry >>= WordBits;
            }

            product[row + right.Length] = (uint)carry;
        }
    }

    /// <summary>Divides words by one word in place, and answers the remainder.</summary>
    public static uint DivideByWord(Span<uint> words, uint divisor)
    {
        var remainder = 0UL;

        for (var index = words.Length - 1; index >= 0; index--)
        {
            remainder = (remainder << WordBits) | words[index];
            words[index] = (uint)(remainder / divisor);
            remainder %= divisor;
        }

        return (uint)remainder;
    }

    // Knuth, The Art of Computer Programming, volume 2, 4.3.1, algorithm D. Both numbers are first moved left until
    // the divisor's highest bit is set, because a quotient word guessed from the highest words is then at most 2 too large.
    /// <summary>Divides words by a divisor of at least two words, leaving the remainder in their place.</summary>
    /// <param name="words">The dividend with one more word at the high end, which is 0. Receives the remainder.</param>
    /// <param name="divisor">The divisor, whose highest word is not 0. It is moved left and not moved back.</param>
    /// <param name="quotient">Receives the quotient: as many words as the dividend has more than the divisor, and one.</param>
    public static void Divide(Span<uint> words, Span<uint> divisor, Span<uint> quotient)
    {
        var shift = BitOperations.LeadingZeroCount(divisor[^1]);
        ShiftLeft(words, shift);
        ShiftLeft(divisor, shift);

        for (var place = quotient.Length - 1; place >= 0; place--)
        {
            var window = words.Slice(place, divisor.Length + 1);
            var guess = GuessQuotientWord(window, divisor);

            if (SubtractMultiple(window, divisor, guess))
            {
                AddBack(window, divisor);
                guess--;
            }

            quotient[place] = guess;
        }

        ShiftRight(words, shift);
    }

    // The highest two words over the divisor's highest one, brought down while the next word shows that it is too large.
    // What is left can still be too large by 1, for about 2 of every 2^32 divisors.
    private static uint GuessQuotientWord(ReadOnlySpan<uint> window, ReadOnlySpan<uint> divisor)
    {
        var high = ((ulong)window[^1] << WordBits) | window[^2];
        var guess = high / divisor[^1];
        var rest = high % divisor[^1];

        while (guess >= Base || guess * divisor[^2] > ((rest << WordBits) | window[^3]))
        {
            guess--;
            rest += divisor[^1];

            if (rest >= Base)
            {
                break;
            }
        }

        return (uint)guess;
    }

    // Whether the multiple was larger than the window, which then holds the difference plus one more power of the base.
    private static bool SubtractMultiple(Span<uint> window, ReadOnlySpan<uint> divisor, uint multiple)
    {
        var carry = 0UL;

        for (var index = 0; index < divisor.Length; index++)
        {
            carry += (ulong)divisor[index] * multiple;
            var taken = (uint)carry;
            carry = (carry >> WordBits) + (window[index] < taken ? 1UL : 0UL);
            window[index] -= taken;
        }

        var isTooLarge = window[^1] < carry;
        window[^1] -= (uint)carry;

        return isTooLarge;
    }

    private static void AddBack(Span<uint> window, ReadOnlySpan<uint> divisor)
    {
        var carry = 0UL;

        for (var index = 0; index < divisor.Length; index++)
        {
            carry += (ulong)window[index] + divisor[index];
            window[index] = (uint)carry;
            carry >>= WordBits;
        }

        window[^1] += (uint)carry;
    }

    private static void ShiftLeft(Span<uint> words, int bits)
    {
        for (var index = words.Length - 1; index > 0; index--)
        {
            words[index] = (uint)((((ulong)words[index] << WordBits) | words[index - 1]) >> (WordBits - bits));
        }

        words[0] <<= bits;
    }

    private static void ShiftRight(Span<uint> words, int bits)
    {
        for (var index = 0; index < words.Length - 1; index++)
        {
            words[index] = (uint)((((ulong)words[index + 1] << WordBits) | words[index]) >> bits);
        }

        words[^1] >>= bits;
    }
}
