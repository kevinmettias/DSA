using System.Runtime.CompilerServices;

namespace DSAExperimentation.Values.Numbers.Integers.Words;

// Up to four words inside the value itself, so nothing is allocated. An integer kept here goes up to 2^128 − 1 on either
// side of 0, and a result beyond that is refused.
/// <summary>At most four words, kept inside the value.</summary>
public readonly struct FourWords : IWordSequence<FourWords>
{
    private const int Capacity = 4;

    private readonly Buffer _words;

    private FourWords(Buffer words, int length)
    {
        _words = words;
        Length = length;
    }

    /// <inheritdoc/>
    public int Length { get; }

    /// <inheritdoc/>
    public uint Get(int index) => _words[index];

    /// <inheritdoc/>
    public static FourWords Of(ReadOnlySpan<uint> words)
    {
        if (words.Length > Capacity)
        {
            throw new OverflowException($"An integer of {words.Length} words does not fit in {Capacity}.");
        }

        Buffer kept = default;
        words.CopyTo(kept);

        return new(kept, words.Length);
    }

    [InlineArray(Capacity)]
    private struct Buffer
    {
        private uint _first;
    }
}
