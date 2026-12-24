namespace DSAExperimentation.Domain.Computing.TextEncodings;

// Unicode numbers its characters from 0 to 10FFFF, seventeen planes of 65,536. The numbers D800 to DFFF
// are set aside for UTF-16, which writes a character past the first plane as two of them, so they stand
// for no character themselves: the rest are the scalar values, which every encoding form can write.
// Which character a number stands for is a writing system's fact and is not stated here.
/// <summary>Unicode's scalar values: the numbers an encoding writes.</summary>
public static class UnicodeScalars
{
    /// <summary>The largest scalar value, U+10FFFF.</summary>
    public const int Largest = 0x10FFFF;

    /// <summary>The first of the numbers set aside for UTF-16's surrogates, U+D800.</summary>
    public const int FirstSurrogate = 0xD800;

    /// <summary>The last of the numbers set aside for UTF-16's surrogates, U+DFFF.</summary>
    public const int LastSurrogate = 0xDFFF;

    /// <summary>What a reader puts for bytes that encode nothing, U+FFFD.</summary>
    public const int Replacement = 0xFFFD;

    /// <summary>
    /// The byte order mark, U+FEFF: written first, its bytes tell the order the rest are in, since the
    /// number with its bytes exchanged, U+FFFE, is no character.
    /// </summary>
    public const int ByteOrderMark = 0xFEFF;

    /// <summary>Finds whether a number is a scalar value.</summary>
    /// <param name="number">The number.</param>
    /// <returns>Whether it is in Unicode's range and no surrogate.</returns>
    public static bool Has(int number) => (uint)number <= Largest && number is < FirstSurrogate or > LastSurrogate;
}
