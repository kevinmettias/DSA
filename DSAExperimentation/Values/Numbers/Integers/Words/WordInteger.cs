using System.Globalization;
using DSAExperimentation.Domain.Mathematics.Relation;
using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Values.Numbers.Integers.Words;

// An integer of any size, built from an indexed sequence of machine words and a sign. The arithmetic is WordArithmetic's,
// and where the words are kept is the one choice: ArrayWords for a number of any size, FourWords for one of at most 128
// bits that allocates nothing. BigInteger is the version written for speed, and the tests hold this one to it.
//
// One number is written in one way: no zeros at the high end, and 0 has no words and is not negative. So the default value
// is 0, and equal numbers have equal parts.
/// <summary>An integer built from machine words, with every result exact or refused by the storage.</summary>
/// <typeparam name="TWords">Where the words are kept, and so how many there can be.</typeparam>
public readonly struct WordInteger<TWords> :
    IEuclideanRing<WordInteger<TWords>>, ITotalOrder<WordInteger<TWords>>, IEquatable<WordInteger<TWords>>, IComparable<WordInteger<TWords>>
    where TWords : struct, IWordSequence<TWords>
{
    private const int StackWords = 64;
    private const int WordBits = 32;
    private const uint DecimalGroup = 1_000_000_000;
    private const int DecimalGroupDigits = 9;

    private readonly TWords _words;
    private readonly bool _isNegative;

    private WordInteger(ReadOnlySpan<uint> words, bool isNegative)
    {
        var kept = WordArithmetic.WithoutLeadingZeros(words);
        _words = TWords.Of(kept);
        _isNegative = isNegative && !kept.IsEmpty;
    }

    /// <summary>−1, 0 or 1.</summary>
    public int Sign => _words.Length == 0 ? 0 : _isNegative ? -1 : 1;

    /// <summary>The words of the number's size, lowest first, without zeros at the high end.</summary>
    public TWords Words => _words;

    /// <summary>0.</summary>
    public static WordInteger<TWords> Identity => default;

    /// <summary>1.</summary>
    public static WordInteger<TWords> One => new([1], false);

    /// <summary>Makes the integer equal to a machine integer.</summary>
    /// <param name="value">The machine integer.</param>
    /// <returns>The same number.</returns>
    public static implicit operator WordInteger<TWords>(long value)
    {
        var size = value < 0 ? 0UL - (ulong)value : (ulong)value;

        return new([(uint)size, (uint)(size >> WordBits)], value < 0);
    }

    /// <summary>Makes an integer from a sign and the words of its size.</summary>
    /// <param name="words">The words, lowest first; zeros at the high end are left out.</param>
    /// <param name="isNegative">Whether the number is below 0. It says nothing about 0 itself.</param>
    /// <returns>The integer.</returns>
    /// <exception cref="OverflowException">The storage has no room for the words.</exception>
    public static WordInteger<TWords> FromWords(ReadOnlySpan<uint> words, bool isNegative) => new(words, isNegative);

    /// <inheritdoc/>
    public static WordInteger<TWords> Combine(WordInteger<TWords> left, WordInteger<TWords> right)
    {
        var compared = WordArithmetic.Compare(left._words, right._words);
        var (larger, smaller) = compared >= 0 ? (left, right) : (right, left);
        var count = larger._words.Length + 1;
        var result = count <= StackWords ? stackalloc uint[count] : new uint[count];

        if (left._isNegative == right._isNegative)
        {
            WordArithmetic.Add(larger._words, smaller._words, result);
        }
        else
        {
            WordArithmetic.Subtract(larger._words, smaller._words, result);
            result[^1] = 0;
        }

        return new(result, larger._isNegative);
    }

    /// <inheritdoc/>
    public static WordInteger<TWords> Invert(WordInteger<TWords> value) => new(value._words, !value._isNegative);

    /// <inheritdoc/>
    public static WordInteger<TWords> Multiply(WordInteger<TWords> left, WordInteger<TWords> right)
    {
        var count = left._words.Length + right._words.Length;
        var product = count <= StackWords ? stackalloc uint[count] : new uint[count];
        product.Clear();
        WordArithmetic.Multiply(left._words, right._words, product);

        return new(product, left._isNegative != right._isNegative);
    }

    /// <inheritdoc/>
    public static (WordInteger<TWords> Quotient, WordInteger<TWords> Remainder) DivideWithRemainder(
        WordInteger<TWords> dividend, WordInteger<TWords> divisor)
    {
        if (divisor._words.Length == 0)
        {
            throw new DivideByZeroException();
        }

        if (WordArithmetic.Compare(dividend._words, divisor._words) < 0)
        {
            return (Identity, dividend);
        }

        var count = dividend._words.Length + 1;
        var rest = count <= StackWords ? stackalloc uint[count] : new uint[count];
        CopyWords(dividend._words, rest);
        rest[^1] = 0;
        var isNegative = dividend._isNegative != divisor._isNegative;

        if (divisor._words.Length == 1)
        {
            var remainder = WordArithmetic.DivideByWord(rest, divisor._words.Get(0));

            return (new(rest, isNegative), new([remainder], dividend._isNegative));
        }

        var parts = divisor._words.Length <= StackWords ? stackalloc uint[divisor._words.Length] : new uint[divisor._words.Length];
        CopyWords(divisor._words, parts);
        var places = count - parts.Length;
        var quotient = places <= StackWords ? stackalloc uint[places] : new uint[places];
        WordArithmetic.Divide(rest, parts, quotient);

        return (new(quotient, isNegative), new(rest, dividend._isNegative));
    }

    /// <inheritdoc/>
    public static bool LessThanOrEqual(WordInteger<TWords> left, WordInteger<TWords> right) => left.CompareTo(right) <= 0;

    /// <inheritdoc/>
    public int CompareTo(WordInteger<TWords> other)
    {
        if (_isNegative != other._isNegative)
        {
            return _isNegative ? -1 : 1;
        }

        var sizes = WordArithmetic.Compare(_words, other._words);

        return _isNegative ? -sizes : sizes;
    }

    /// <inheritdoc/>
    public bool Equals(WordInteger<TWords> other) => CompareTo(other) == 0;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is WordInteger<TWords> other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        HashCode hash = default;
        hash.Add(_isNegative);

        for (var index = 0; index < _words.Length; index++)
        {
            hash.Add(_words.Get(index));
        }

        return hash.ToHashCode();
    }

    /// <summary>Writes the number in decimal, as BigInteger does.</summary>
    /// <returns>The decimal digits, after a minus sign when the number is below 0.</returns>
    public override string ToString()
    {
        var rest = new uint[_words.Length];
        CopyWords(_words, rest);
        List<string> groups = [];

        while (rest.AsSpan().ContainsAnyExcept(0u))
        {
            groups.Add(WordArithmetic.DivideByWord(rest, DecimalGroup).ToString(CultureInfo.InvariantCulture).PadLeft(DecimalGroupDigits, '0'));
        }

        groups.Reverse();
        var digits = string.Concat(groups).TrimStart('0');

        return digits.Length == 0 ? "0" : _isNegative ? $"-{digits}" : digits;
    }

    private static void CopyWords(in TWords words, Span<uint> copy)
    {
        for (var index = 0; index < words.Length; index++)
        {
            copy[index] = words.Get(index);
        }
    }

    // Changing the sign keeps the words, so they are not copied.
    private WordInteger(TWords words, bool isNegative)
    {
        _words = words;
        _isNegative = isNegative && words.Length > 0;
    }
}
