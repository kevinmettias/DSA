namespace DSAExperimentation.Domain.Computing.FloatingPoint;

/// <summary>IEEE 754's binary32 format, .NET's float: 8 exponent bits and 23 fraction bits.</summary>
public readonly struct Binary32 : IBinaryFloatFormat
{
    private const int ExponentBitCount = 8;
    private const int FractionBitCount = 23;

    /// <inheritdoc/>
    public static int ExponentBits => ExponentBitCount;

    /// <inheritdoc/>
    public static int FractionBits => FractionBitCount;
}
