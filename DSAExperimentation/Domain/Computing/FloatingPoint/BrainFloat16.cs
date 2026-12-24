namespace DSAExperimentation.Domain.Computing.FloatingPoint;

// Not one of IEEE 754's formats but built to its rules: binary32 cut to its upper half, so it keeps
// binary32's range and gives up precision, where binary16 divides the same sixteen bits the other way.
/// <summary>The bfloat16 format: 8 exponent bits and 7 fraction bits.</summary>
public readonly struct BrainFloat16 : IBinaryFloatFormat
{
    private const int FractionBitCount = 7;

    /// <inheritdoc/>
    public static int ExponentBits => Binary32.ExponentBits;

    /// <inheritdoc/>
    public static int FractionBits => FractionBitCount;
}
