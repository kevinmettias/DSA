namespace DSAExperimentation.Domain.Computing.TextEncodings;

// A character encoding, one scalar value at a time: which bytes stand for it, and which it is that some
// bytes begin with. Reading what an encoding wrote gives the scalar back and the bytes it took; the
// codec that runs over a whole text is an engine over this (TextCodec).
/// <summary>A character encoding: the bytes that stand for each scalar value.</summary>
public interface ITextEncoding
{
    /// <summary>The most bytes one scalar takes.</summary>
    static abstract int MostBytes { get; }

    /// <summary>Writes a scalar value.</summary>
    /// <param name="scalar">The scalar value.</param>
    /// <param name="bytes">Where the bytes go, at least <see cref="MostBytes"/> long.</param>
    /// <returns>How many bytes were written, or 0 when the encoding has none for it.</returns>
    static abstract int Write(int scalar, Span<byte> bytes);

    /// <summary>Reads the scalar value some bytes begin with.</summary>
    /// <param name="bytes">The bytes, at least one.</param>
    /// <param name="scalar">The scalar, or <see cref="UnicodeScalars.Replacement"/> when the bytes begin with none.</param>
    /// <param name="length">How many bytes it took; when there is none, how many to pass over, at least one.</param>
    /// <returns>Whether the bytes begin with a scalar.</returns>
    static abstract bool TryRead(ReadOnlySpan<byte> bytes, out int scalar, out int length);
}
