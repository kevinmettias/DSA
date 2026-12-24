using DSAExperimentation.Domain.Computing.Binary;

namespace DSAExperimentation.Domain.Computing.TextEncodings;

/// <summary>UTF-32: every scalar its own number in four bytes, in a byte order.</summary>
/// <typeparam name="TOrder">The order of the four bytes.</typeparam>
public readonly struct Utf32<TOrder> : ITextEncoding
    where TOrder : struct, IByteOrder
{
    private const int UnitBytes = 4;

    /// <inheritdoc/>
    public static int MostBytes => UnitBytes;

    /// <inheritdoc/>
    public static int Write(int scalar, Span<byte> bytes)
    {
        if (!UnicodeScalars.Has(scalar))
        {
            return 0;
        }

        ByteOrder<TOrder>.Write((ulong)scalar, bytes[..UnitBytes]);
        return UnitBytes;
    }

    /// <inheritdoc/>
    public static bool TryRead(ReadOnlySpan<byte> bytes, out int scalar, out int length)
    {
        length = Math.Min(UnitBytes, bytes.Length);
        var number = length == UnitBytes ? ByteOrder<TOrder>.Read(bytes[..UnitBytes]) : ulong.MaxValue;
        var isScalar = number <= UnicodeScalars.Largest && UnicodeScalars.Has((int)number);
        scalar = isScalar ? (int)number : UnicodeScalars.Replacement;

        return isScalar;
    }
}
