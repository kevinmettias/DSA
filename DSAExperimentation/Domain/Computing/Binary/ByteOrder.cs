namespace DSAExperimentation.Domain.Computing.Binary;

/// <summary>Reads and writes unsigned numbers of up to eight bytes in a byte order.</summary>
/// <typeparam name="TOrder">The order, <see cref="LittleEndian"/> or <see cref="BigEndian"/>.</typeparam>
public static class ByteOrder<TOrder>
    where TOrder : struct, IByteOrder
{
    private const int BitsPerByte = 8;

    /// <summary>Reads a number.</summary>
    /// <param name="bytes">All of its bytes, at most eight.</param>
    /// <returns>The number.</returns>
    public static ulong Read(ReadOnlySpan<byte> bytes)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bytes.Length, sizeof(ulong));
        var number = 0UL;

        for (var place = 0; place < bytes.Length; place++)
        {
            number |= (ulong)bytes[place] << (BitsPerByte * TOrder.SignificanceAt(place, bytes.Length));
        }

        return number;
    }

    /// <summary>Writes a number, dropping the bytes there is no room for.</summary>
    /// <param name="number">The number.</param>
    /// <param name="bytes">Where its bytes go, as many as it is to have: at most eight.</param>
    public static void Write(ulong number, Span<byte> bytes)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bytes.Length, sizeof(ulong));

        for (var place = 0; place < bytes.Length; place++)
        {
            bytes[place] = (byte)(number >> (BitsPerByte * TOrder.SignificanceAt(place, bytes.Length)));
        }
    }
}
