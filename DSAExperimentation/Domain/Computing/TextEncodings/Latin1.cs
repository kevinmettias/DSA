namespace DSAExperimentation.Domain.Computing.TextEncodings;

/// <summary>ISO 8859-1: Unicode's first 256 numbers, a byte each.</summary>
public readonly struct Latin1 : ISingleByteEncoding
{
    /// <inheritdoc/>
    public static int ScalarOf(byte value) => value;
}
