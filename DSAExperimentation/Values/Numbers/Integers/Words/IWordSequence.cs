using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Values.Numbers.Integers.Words;

// Where an integer keeps its machine words: a sequence read by position that can also be made from the words of a result.
// The number is written in base 2^32 with the lowest word first, so position i counts 2^(32·i). How many words there can
// be is the storage's decision, and it is what sets the size of the integer.
/// <summary>An indexed sequence of 32-bit words that holds the size of an integer, lowest word first.</summary>
/// <typeparam name="TSelf">The storage itself. Its default value holds no words, which stands for 0.</typeparam>
public interface IWordSequence<TSelf> : IRandomAccessSequence<uint>
    where TSelf : struct, IWordSequence<TSelf>
{
    /// <summary>Copies the words of a result into a new sequence.</summary>
    /// <param name="words">The words, lowest first.</param>
    /// <returns>A sequence of the same words.</returns>
    /// <exception cref="OverflowException">The storage has no room for so many words.</exception>
    static abstract TSelf Of(ReadOnlySpan<uint> words);
}
