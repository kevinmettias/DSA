namespace DSAExperimentation.Domain.Computing.TextEncodings;

/// <summary>A code page as a text encoding: one byte a character, and no byte for the characters it lacks.</summary>
/// <typeparam name="TPage">The code page, such as <see cref="Windows1252"/>.</typeparam>
public readonly struct SingleByte<TPage> : ITextEncoding
    where TPage : struct, ISingleByteEncoding
{
    // The page turned round once: the byte for each character it has.
    private static readonly Dictionary<int, byte> Bytes = Enumerable.Range(0, byte.MaxValue + 1)
        .Where(value => TPage.ScalarOf((byte)value) >= 0)
        .ToDictionary(value => TPage.ScalarOf((byte)value), value => (byte)value);

    /// <inheritdoc/>
    public static int MostBytes => 1;

    /// <inheritdoc/>
    public static int Write(int scalar, Span<byte> bytes)
    {
        if (!Bytes.TryGetValue(scalar, out var value))
        {
            return 0;
        }

        bytes[0] = value;
        return 1;
    }

    /// <inheritdoc/>
    public static bool TryRead(ReadOnlySpan<byte> bytes, out int scalar, out int length)
    {
        (scalar, length) = (TPage.ScalarOf(bytes[0]), 1);

        if (scalar >= 0)
        {
            return true;
        }

        scalar = UnicodeScalars.Replacement;
        return false;
    }
}
