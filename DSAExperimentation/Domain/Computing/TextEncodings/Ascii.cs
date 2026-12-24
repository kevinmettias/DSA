namespace DSAExperimentation.Domain.Computing.TextEncodings;

// The American Standard Code for Information Interchange (1963): seven bits, so the upper half of a
// byte's values is undefined. Unicode's first 128 numbers are its characters, and Latin1, Windows1252
// and Utf8 all write them as ASCII does, so an ASCII text is a text in any of the three.
/// <summary>ASCII: 128 characters, a byte each with its top bit clear.</summary>
public readonly struct Ascii : ISingleByteEncoding
{
    /// <summary>How many characters ASCII has, 128.</summary>
    public const int Count = 0x80;

    /// <inheritdoc/>
    public static int ScalarOf(byte value) => value < Count ? value : -1;
}
