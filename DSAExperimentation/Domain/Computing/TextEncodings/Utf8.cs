namespace DSAExperimentation.Domain.Computing.TextEncodings;

// UTF-8 (Thompson and Pike, 1992; RFC 3629). A scalar below 80 is its own byte, as in ASCII. A larger one
// takes two, three or four: a leading byte that starts with as many ones as there are bytes and then a
// zero, and continuing bytes that start with 10 and carry six bits each. So a byte says by itself
// whether it is a character, starts one or continues one, and a reader dropped anywhere finds the next
// character within three bytes. Bytes also sort as the scalars do.
//
//   up to      7F   0xxxxxxx
//   up to     7FF   110xxxxx 10xxxxxx
//   up to    FFFF   1110xxxx 10xxxxxx 10xxxxxx
//   up to  10FFFF   11110xxx 10xxxxxx 10xxxxxx 10xxxxxx
//
// Only the shortest form is allowed, and no surrogate, so after some leading bytes the second byte has
// a narrower range. A reader passes over the longest run of bytes that could have begun a character and
// did not, as the Unicode Standard recommends (section 3.9), so what follows is still read.
/// <summary>UTF-8: one to four bytes a scalar, ASCII unchanged.</summary>
public readonly struct Utf8 : ITextEncoding
{
    private const int LongestForm = 4;
    private const int BitsPerContinuing = 6;
    private const int Continuing = 0x80;
    private const int ContinuingPayload = 0x3F;

    // By the number of continuing bytes: the largest scalar of the form and its leading byte's own bits.
    private static ReadOnlySpan<int> LargestOfForm => [0x7F, 0x7FF, 0xFFFF, UnicodeScalars.Largest];

    private static ReadOnlySpan<int> LeadingBits => [0x00, 0xC0, 0xE0, 0xF0];

    /// <inheritdoc/>
    public static int MostBytes => LongestForm;

    /// <summary>Finds whether a byte continues a character, 10xxxxxx.</summary>
    /// <param name="value">The byte.</param>
    /// <returns>Whether it does; every other byte is a character or starts one, or is never used.</returns>
    public static bool IsContinuing(byte value) => (value & ~ContinuingPayload) == Continuing;

    /// <inheritdoc/>
    public static int Write(int scalar, Span<byte> bytes)
    {
        if (!UnicodeScalars.Has(scalar))
        {
            return 0;
        }

        var continuing = 0;

        while (scalar > LargestOfForm[continuing])
        {
            continuing++;
        }

        bytes[0] = (byte)(LeadingBits[continuing] | (scalar >> (BitsPerContinuing * continuing)));

        for (var place = 1; place <= continuing; place++)
        {
            bytes[place] = (byte)(Continuing | ((scalar >> (BitsPerContinuing * (continuing - place))) & ContinuingPayload));
        }

        return continuing + 1;
    }

    /// <inheritdoc/>
    public static bool TryRead(ReadOnlySpan<byte> bytes, out int scalar, out int length)
    {
        var leading = bytes[0];
        length = 1;

        if (leading < Ascii.Count)
        {
            scalar = leading;
            return true;
        }

        var continuing = ContinuingAfter(leading);
        scalar = leading & (ContinuingPayload >> continuing);

        while (length <= continuing && length < bytes.Length && MayFollow(scalar, bytes[length], continuing, continuing - length))
        {
            scalar = (scalar << BitsPerContinuing) | (bytes[length] & ContinuingPayload);
            length++;
        }

        if (continuing > 0 && length > continuing)
        {
            return true;
        }

        scalar = UnicodeScalars.Replacement;
        return false;
    }

    // How many bytes continue a character from its leading byte: 0 when the byte leads none.
    private static int ContinuingAfter(byte leading)
    {
        for (var continuing = LongestForm - 1; continuing > 0; continuing--)
        {
            if (leading >= LeadingBits[continuing])
            {
                return (leading & ~(ContinuingPayload >> continuing)) == LeadingBits[continuing] ? continuing : 0;
            }
        }

        return 0;
    }

    // Whether a byte continues what was read of a form, with some bytes to come after it. The scalars the
    // bytes to come can complete run from all zeros to all ones: some must need this form, be in range and
    // be no surrogate.
    private static bool MayFollow(int read, byte value, int form, int toCome)
    {
        if (!IsContinuing(value))
        {
            return false;
        }

        var smallest = ((read << BitsPerContinuing) | (value & ContinuingPayload)) << (BitsPerContinuing * toCome);
        var largest = smallest | ((1 << (BitsPerContinuing * toCome)) - 1);

        return largest > LargestOfForm[form - 1]
            && smallest <= UnicodeScalars.Largest
            && !(smallest >= UnicodeScalars.FirstSurrogate && largest <= UnicodeScalars.LastSurrogate);
    }
}
