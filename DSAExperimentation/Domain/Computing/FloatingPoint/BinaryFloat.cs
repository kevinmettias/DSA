namespace DSAExperimentation.Domain.Computing.FloatingPoint;

// What IEEE 754 says of every binary format, from its two widths. An encoding is a sign bit, then the
// exponent field, then the fraction. An exponent field of all ones holds the infinities, with a zero
// fraction, and the NaNs, whose top fraction bit says quiet or signaling; one of all zeros holds the
// zeros and the subnormals; every other is a normal number, 1.fraction times 2 to the field less the bias.
//
// An encoding is given in the low bits of a ulong and a value as a double, which holds every value of
// every format here exactly. Going to a format rounds: to the nearest value, and to the one with an even
// last bit when two are as near, which is IEEE's default. Encodings of one sign count up with their
// values, across the step from the subnormals, from one power of two to the next and up to the infinity
// past the largest, so a rounding that carries out of the fraction needs no case of its own.
/// <summary>The facts and encodings of a binary floating-point format, from its field widths.</summary>
/// <typeparam name="TFormat">The format, such as <see cref="Binary16"/>.</typeparam>
public static class BinaryFloat<TFormat>
    where TFormat : struct, IBinaryFloatFormat
{
    /// <summary>The encoding's bits: the sign, the exponent field and the fraction.</summary>
    public static int Bits => 1 + TFormat.ExponentBits + TFormat.FractionBits;

    /// <summary>What a normal number's exponent field exceeds its exponent by.</summary>
    public static int ExponentBias => (1 << (TFormat.ExponentBits - 1)) - 1;

    /// <summary>The gap between 1 and the next value.</summary>
    public static double MachineEpsilon => Math.ScaleB(1, -TFormat.FractionBits);

    /// <summary>The smallest positive normal number.</summary>
    public static double SmallestNormal => Math.ScaleB(1, 1 - ExponentBias);

    /// <summary>The smallest positive number, a subnormal.</summary>
    public static double SmallestSubnormal => Math.ScaleB(1, SmallestExponent);

    /// <summary>The largest finite number.</summary>
    public static double Largest => Math.ScaleB(2 - MachineEpsilon, ExponentBias);

    private static ulong FractionMask => (1UL << TFormat.FractionBits) - 1;

    private static ulong SignBit => 1UL << (Bits - 1);

    private static ulong ExponentMask => SignBit - 1 - FractionMask;

    private static ulong QuietBit => 1UL << (TFormat.FractionBits - 1);

    // The exponent of a subnormal's last bit, and of the smallest normal numbers' last bits.
    private static int SmallestExponent => 1 - ExponentBias - TFormat.FractionBits;

    /// <summary>Sorts an encoding into its IEEE 754 class.</summary>
    /// <param name="encoding">The encoding, in the low <see cref="Bits"/> bits.</param>
    /// <returns>Its class.</returns>
    public static FloatingPointClass ClassOf(ulong encoding)
    {
        var isNegative = (encoding & SignBit) != 0;
        var exponent = encoding & ExponentMask;
        var fraction = encoding & FractionMask;

        if (exponent == ExponentMask)
        {
            return fraction == 0 ? Signed(isNegative, FloatingPointClass.NegativeInfinity, FloatingPointClass.PositiveInfinity)
                : (fraction & QuietBit) != 0 ? FloatingPointClass.QuietNaN
                : FloatingPointClass.SignalingNaN;
        }

        return exponent != 0 ? Signed(isNegative, FloatingPointClass.NegativeNormal, FloatingPointClass.PositiveNormal)
            : fraction != 0 ? Signed(isNegative, FloatingPointClass.NegativeSubnormal, FloatingPointClass.PositiveSubnormal)
            : Signed(isNegative, FloatingPointClass.NegativeZero, FloatingPointClass.PositiveZero);
    }

    /// <summary>Reads an encoding.</summary>
    /// <param name="encoding">The encoding, in the low <see cref="Bits"/> bits.</param>
    /// <returns>Its value, exactly; a NaN for every NaN.</returns>
    public static double Decode(ulong encoding)
    {
        var sign = (encoding & SignBit) != 0 ? -1.0 : 1.0;
        var field = (int)((encoding & ExponentMask) >> TFormat.FractionBits);
        var fraction = encoding & FractionMask;

        if ((encoding & ExponentMask) == ExponentMask)
        {
            return fraction != 0 ? double.NaN : sign * double.PositiveInfinity;
        }

        // A subnormal has the smallest normal numbers' exponent and no implied bit.
        var significand = field == 0 ? fraction : fraction | (FractionMask + 1);

        return sign * Math.ScaleB(significand, SmallestExponent + Math.Max(field, 1) - 1);
    }

    /// <summary>Rounds a double to the format: to the nearest value, to an even last bit on a tie.</summary>
    /// <param name="value">The double.</param>
    /// <returns>The encoding of the value it rounds to; for a NaN, the quiet one with no other bit set.</returns>
    public static ulong Encode(double value)
    {
        if (double.IsNaN(value))
        {
            return ExponentMask | QuietBit;
        }

        var sign = double.IsNegative(value) ? SignBit : 0;
        var magnitude = Math.Abs(value);

        return sign | (double.IsInfinity(magnitude) ? ExponentMask : Math.Min(ExponentMask, EncodeFinite(magnitude)));
    }

    // The magnitude counted in steps of the last bit it can have here. From one power of two to the next
    // there are as many steps as encodings, so the count and the powers passed add up to the encoding.
    private static ulong EncodeFinite(double magnitude)
    {
        if (magnitude == 0)
        {
            return 0;
        }

        var lastBit = Math.Max(Math.ILogB(magnitude) - TFormat.FractionBits, SmallestExponent);
        var powersPassed = (ulong)(lastBit - SmallestExponent);

        return RoundedToEven(magnitude, lastBit) + (powersPassed << TFormat.FractionBits);
    }

    // magnitude / 2^lastBit as a whole number, from the double's own integer significand.
    private static ulong RoundedToEven(double magnitude, int lastBit)
    {
        var bits = BitConverter.DoubleToUInt64Bits(magnitude);
        var field = (int)(bits >> Binary64.FractionBits);
        var fraction = bits & ((1UL << Binary64.FractionBits) - 1);
        var significand = field == 0 ? fraction : fraction | (1UL << Binary64.FractionBits);
        var exponent = Math.Max(field, 1) - Binary64.ExponentBias - Binary64.FractionBits;
        var dropped = lastBit - exponent;

        if (dropped <= 0)
        {
            return significand;
        }

        // The significand is below half of a last bit that far above it, and rounds to nothing.
        if (dropped > Binary64.FractionBits + 1)
        {
            return 0;
        }

        var kept = significand >> dropped;
        var rest = significand & ((1UL << dropped) - 1);
        var half = 1UL << (dropped - 1);
        var roundsUp = rest > half || (rest == half && (kept & 1) != 0);

        return kept + (roundsUp ? 1UL : 0UL);
    }

    private static FloatingPointClass Signed(bool isNegative, FloatingPointClass negative, FloatingPointClass positive) =>
        isNegative ? negative : positive;
}
