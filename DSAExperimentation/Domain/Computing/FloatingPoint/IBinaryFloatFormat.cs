namespace DSAExperimentation.Domain.Computing.FloatingPoint;

// A binary floating-point format is two widths; everything else about it follows from them and is
// BinaryFloat's. Formats of at most 64 bits are held here, and none wider than binary64, so that every
// value of every format is a double.
/// <summary>A binary floating-point format of at most 64 bits: the widths of its exponent and fraction fields.</summary>
public interface IBinaryFloatFormat
{
    /// <summary>The exponent field's bits, 2 to 11.</summary>
    static abstract int ExponentBits { get; }

    /// <summary>The stored fraction bits, 1 to 52; the significand has one more, implied.</summary>
    static abstract int FractionBits { get; }
}
