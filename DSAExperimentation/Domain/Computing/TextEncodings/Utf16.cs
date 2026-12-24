using DSAExperimentation.Domain.Computing.Binary;

namespace DSAExperimentation.Domain.Computing.TextEncodings;

// UTF-16, what .NET's char is a unit of. A scalar of the first plane is one unit of sixteen bits. One
// past it is two: less 10000 it has twenty bits, the upper ten added to D800 and the lower ten to DC00,
// both among the numbers no character has, so a unit says by itself which half it is.
/// <summary>UTF-16: one unit of two bytes a scalar, or a surrogate pair, in a byte order.</summary>
/// <typeparam name="TOrder">The order of a unit's two bytes.</typeparam>
public readonly struct Utf16<TOrder> : ITextEncoding
    where TOrder : struct, IByteOrder
{
    private const int UnitBytes = 2;
    private const int FirstPastTheFirstPlane = 0x10000;
    private const int FirstLowSurrogate = 0xDC00;
    private const int BitsPerSurrogate = 10;
    private const int SurrogatePayload = (1 << BitsPerSurrogate) - 1;

    /// <inheritdoc/>
    public static int MostBytes => 2 * UnitBytes;

    /// <inheritdoc/>
    public static int Write(int scalar, Span<byte> bytes)
    {
        if (!UnicodeScalars.Has(scalar))
        {
            return 0;
        }

        if (scalar < FirstPastTheFirstPlane)
        {
            ByteOrder<TOrder>.Write((ulong)scalar, bytes[..UnitBytes]);
            return UnitBytes;
        }

        var offset = scalar - FirstPastTheFirstPlane;
        ByteOrder<TOrder>.Write((ulong)(UnicodeScalars.FirstSurrogate + (offset >> BitsPerSurrogate)), bytes[..UnitBytes]);
        ByteOrder<TOrder>.Write((ulong)(FirstLowSurrogate + (offset & SurrogatePayload)), bytes[UnitBytes..MostBytes]);
        return MostBytes;
    }

    /// <inheritdoc/>
    public static bool TryRead(ReadOnlySpan<byte> bytes, out int scalar, out int length)
    {
        length = Math.Min(UnitBytes, bytes.Length);
        scalar = length == UnitBytes ? UnitAt(bytes, 0) : UnicodeScalars.FirstSurrogate;

        if (UnicodeScalars.Has(scalar))
        {
            return true;
        }

        var low = bytes.Length >= MostBytes ? UnitAt(bytes, UnitBytes) : 0;

        if (scalar < FirstLowSurrogate && low is >= FirstLowSurrogate and <= UnicodeScalars.LastSurrogate)
        {
            scalar = FirstPastTheFirstPlane + ((scalar - UnicodeScalars.FirstSurrogate) << BitsPerSurrogate) + (low - FirstLowSurrogate);
            length = MostBytes;
            return true;
        }

        scalar = UnicodeScalars.Replacement;
        return false;
    }

    private static int UnitAt(ReadOnlySpan<byte> bytes, int start) => (int)ByteOrder<TOrder>.Read(bytes.Slice(start, UnitBytes));
}
