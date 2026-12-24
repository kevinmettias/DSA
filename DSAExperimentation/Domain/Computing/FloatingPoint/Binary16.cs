namespace DSAExperimentation.Domain.Computing.FloatingPoint;

/// <summary>IEEE 754's binary16 format, .NET's Half: 5 exponent bits and 10 fraction bits.</summary>
public readonly struct Binary16 : IBinaryFloatFormat
{
    private const int ExponentBitCount = 5;
    private const int FractionBitCount = 10;

    /// <inheritdoc/>
    public static int ExponentBits => ExponentBitCount;

    /// <inheritdoc/>
    public static int FractionBits => FractionBitCount;
}
