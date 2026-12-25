using DSAExperimentation.Domain.Computing.Binary;
using DSAExperimentation.Domain.Computing.TextEncodings;

namespace DSAExperimentation.Transformations.Codes;

/// <summary>Tells a text's encoding from the byte order mark it begins with.</summary>
public static class ByteOrderMarks
{
    // Each encoding's mark is U+FEFF in that encoding. The longest come first: UTF-32's little-endian mark
    // begins with UTF-16's.
    private static readonly (EncodingForm Form, byte[] Mark)[] Marks =
    [
        (EncodingForm.Utf32LittleEndian, MarkIn<Utf32<LittleEndian>>()),
        (EncodingForm.Utf32BigEndian, MarkIn<Utf32<BigEndian>>()),
        (EncodingForm.Utf8, MarkIn<Utf8>()),
        (EncodingForm.Utf16LittleEndian, MarkIn<Utf16<LittleEndian>>()),
        (EncodingForm.Utf16BigEndian, MarkIn<Utf16<BigEndian>>()),
    ];

    /// <summary>Reads the mark, if there is one.</summary>
    /// <param name="bytes">The text's bytes from the first.</param>
    /// <param name="length">How many bytes the mark takes, 0 when there is none.</param>
    /// <returns>The encoding it tells, or <see cref="EncodingForm.Unmarked"/>.</returns>
    public static EncodingForm Read(ReadOnlySpan<byte> bytes, out int length)
    {
        foreach (var (form, mark) in Marks)
        {
            if (bytes.StartsWith(mark))
            {
                length = mark.Length;
                return form;
            }
        }

        length = 0;
        return EncodingForm.Unmarked;
    }

    private static byte[] MarkIn<TEncoding>()
        where TEncoding : struct, ITextEncoding => TextCodec<TEncoding>.Encode("\uFEFF");
}
