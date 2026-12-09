using System.Numerics;

namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// One row of the bit matrix read as the vertices its set bits stand for, in ascending order (program S): the set bits
// are counted once when the view is made, and the index-th is selected by skipping whole words by their counts and then
// clearing the lowest bits of the word it lies in.
/// <summary>A bit-matrix row's set bits read as the vertices they stand for, in ascending order.</summary>
/// <param name="words">The matrix's words.</param>
/// <param name="start">The row's first word.</param>
/// <param name="length">The number of words in the row.</param>
public readonly struct BitRowChildren(ulong[] words, int start, int length) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count { get; } = CountBits(words, start, length);

    /// <inheritdoc/>
    public int Get(int index)
    {
        for (var word = 0; word < length; word++)
        {
            var bits = words[start + word];
            var set = BitOperations.PopCount(bits);

            if (index < set)
            {
                return (word * BitMatrixConstants.BitsPerWord) + SelectBit(bits, index);
            }

            index -= set;
        }

        throw new ArgumentOutOfRangeException(nameof(index));
    }

    // The position of a word's set bit with the given number of set bits below it.
    private static int SelectBit(ulong bits, int index)
    {
        for (var cleared = 0; cleared < index; cleared++)
        {
            bits &= bits - 1;
        }

        return BitOperations.TrailingZeroCount(bits);
    }

    private static int CountBits(ulong[] words, int start, int length)
    {
        var count = 0;

        for (var word = start; word < start + length; word++)
        {
            count += BitOperations.PopCount(words[word]);
        }

        return count;
    }
}
