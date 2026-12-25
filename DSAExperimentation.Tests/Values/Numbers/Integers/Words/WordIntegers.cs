using System.Numerics;
using DSAExperimentation.Values.Numbers.Integers.Words;

namespace DSAExperimentation.Tests;

// Between BigInteger and an integer from words, by the words themselves and not by the arithmetic that is tested.
internal static class WordIntegers
{
    private const int WordBits = 32;
    private const int WordBytes = 4;

    public static WordInteger<TWords> Of<TWords>(BigInteger value)
        where TWords : struct, IWordSequence<TWords>
    {
        var bytes = BigInteger.Abs(value).ToByteArray(isUnsigned: true);
        var words = new uint[(bytes.Length + WordBytes - 1) / WordBytes];

        for (var index = 0; index < bytes.Length; index++)
        {
            words[index / WordBytes] |= (uint)bytes[index] << (index % WordBytes * 8);
        }

        return WordInteger<TWords>.FromWords(words, value.Sign < 0);
    }

    public static BigInteger ValueOf<TWords>(WordInteger<TWords> number)
        where TWords : struct, IWordSequence<TWords>
    {
        var size = BigInteger.Zero;

        for (var index = 0; index < number.Words.Length; index++)
        {
            size += (BigInteger)number.Words.Get(index) << (index * WordBits);
        }

        return number.Sign < 0 ? -size : size;
    }
}
