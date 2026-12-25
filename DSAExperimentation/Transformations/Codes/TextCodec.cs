using System.Text;
using DSAExperimentation.Domain.Computing.TextEncodings;

namespace DSAExperimentation.Transformations.Codes;

// A text's bytes under an encoding and back, one engine for every encoding (ITextEncoding). Decoding
// what encoding wrote gives the text again. Bytes that encode nothing are read as U+FFFD, one for each
// run the encoding passes over, and reading goes on; reading strictly says instead where they are.
// .NET's own encodings do the same work in vectorized form of their own, and the tests hold this to them.
/// <summary>Writes texts as bytes and reads them back, under any character encoding.</summary>
/// <typeparam name="TEncoding">The encoding, such as <see cref="Utf8"/>.</typeparam>
public static class TextCodec<TEncoding>
    where TEncoding : struct, ITextEncoding
{
    /// <summary>Writes a text as bytes.</summary>
    /// <param name="text">The text; an unpaired surrogate in it is written as U+FFFD.</param>
    /// <returns>Its bytes, with no byte order mark.</returns>
    /// <exception cref="ArgumentException">The encoding has no bytes for one of the text's characters.</exception>
    public static byte[] Encode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var bytes = new List<byte>(text.Length);
        Span<byte> written = stackalloc byte[TEncoding.MostBytes];

        foreach (var rune in text.EnumerateRunes())
        {
            var length = TEncoding.Write(rune.Value, written);

            if (length == 0)
            {
                throw new ArgumentException($"The encoding has no bytes for U+{rune.Value:X4}.", nameof(text));
            }

            bytes.AddRange(written[..length]);
        }

        return [.. bytes];
    }

    /// <summary>Reads bytes as a text, with U+FFFD for what encodes nothing.</summary>
    /// <param name="bytes">The bytes.</param>
    /// <returns>The text; a byte order mark, being a character, is part of it.</returns>
    public static string Decode(ReadOnlySpan<byte> bytes)
    {
        var text = new StringBuilder(bytes.Length);

        for (var start = 0; start < bytes.Length;)
        {
            TEncoding.TryRead(bytes[start..], out var scalar, out var length);
            text.Append(new Rune(scalar).ToString());
            start += length;
        }

        return text.ToString();
    }

    /// <summary>Finds where bytes stop being a text.</summary>
    /// <param name="bytes">The bytes.</param>
    /// <returns>The place of the first byte that belongs to no character, or -1 when every one does.</returns>
    public static int FirstError(ReadOnlySpan<byte> bytes)
    {
        for (var start = 0; start < bytes.Length;)
        {
            if (!TEncoding.TryRead(bytes[start..], out _, out var length))
            {
                return start;
            }

            start += length;
        }

        return -1;
    }
}
