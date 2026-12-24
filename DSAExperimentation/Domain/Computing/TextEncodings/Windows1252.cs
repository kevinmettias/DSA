namespace DSAExperimentation.Domain.Computing.TextEncodings;

// Windows's Western European code page, the "ANSI" of Windows: Latin1 but for the 32 bytes 80 to 9F,
// where Latin1 has control characters nobody types and this page has the euro sign, curly quotes, dashes
// and a few letters. Five of the 32 are undefined. A text in one page read as the other shows the
// difference as the odd characters around quotes and dashes.
/// <summary>Windows code page 1252: Latin-1 with 27 characters of its own between 80 and 9F.</summary>
public readonly struct Windows1252 : ISingleByteEncoding
{
    private const int FirstOwn = 0x80;
    private const int Undefined = -1;

    private static ReadOnlySpan<int> Own =>
    [
        0x20AC, Undefined, 0x201A, 0x0192, 0x201E, 0x2026, 0x2020, 0x2021,
        0x02C6, 0x2030, 0x0160, 0x2039, 0x0152, Undefined, 0x017D, Undefined,
        Undefined, 0x2018, 0x2019, 0x201C, 0x201D, 0x2022, 0x2013, 0x2014,
        0x02DC, 0x2122, 0x0161, 0x203A, 0x0153, Undefined, 0x017E, 0x0178,
    ];

    /// <inheritdoc/>
    public static int ScalarOf(byte value)
    {
        var place = value - FirstOwn;

        return (uint)place < (uint)Own.Length ? Own[place] : value;
    }
}
