using System.Numerics;

namespace DSAExperimentation.Values.Numbers.Scaled;

// A signed fixed-point number: a 64-bit raw integer scaled by a power of two, the third numeric
// representation beside Binary and FloatingPoint. Multiplication and division truncate toward zero;
// the binary point is part of the value, so arithmetic requires equal fractional bits.
/// <summary>A signed Q-format fixed-point value with a stated number of fractional bits.</summary>
public readonly record struct FixedPoint :
    IAdditionOperators<FixedPoint, FixedPoint, FixedPoint>, ISubtractionOperators<FixedPoint, FixedPoint, FixedPoint>,
    IUnaryNegationOperators<FixedPoint, FixedPoint>, IMultiplyOperators<FixedPoint, FixedPoint, FixedPoint>,
    IDivisionOperators<FixedPoint, FixedPoint, FixedPoint>
{
    /// <summary>The largest fractional-bit count a 64-bit raw value can scale by.</summary>
    public const int MaxFractionalBits = 62;

    private FixedPoint(long raw, int fractionalBits)
    {
        Raw = raw;
        FractionalBits = fractionalBits;
    }

    /// <summary>The raw integer, scaled by 2^<see cref="FractionalBits"/>.</summary>
    public long Raw { get; }

    /// <summary>The number of low binary bits taken as the fraction.</summary>
    public int FractionalBits { get; }

    /// <summary>The additive identity, zero raw with the given fractional bits.</summary>
    /// <param name="fractionalBits">The number of fractional bits, from zero to 62.</param>
    /// <returns>Zero in that format.</returns>
    public static FixedPoint Zero(int fractionalBits) => FromRaw(0, fractionalBits);

    /// <summary>Makes a value from its raw integer representation.</summary>
    /// <param name="raw">The scaled integer.</param>
    /// <param name="fractionalBits">The number of fractional bits, from zero to 62.</param>
    /// <returns>The fixed-point value.</returns>
    public static FixedPoint FromRaw(long raw, int fractionalBits)
    {
        RequireFractionalBits(fractionalBits);
        return new FixedPoint(raw, fractionalBits);
    }

    /// <summary>Converts an integer to the format, throwing on overflow.</summary>
    /// <param name="value">The integer value.</param>
    /// <param name="fractionalBits">The number of fractional bits.</param>
    /// <returns>The represented value.</returns>
    public static FixedPoint FromInt(long value, int fractionalBits)
    {
        RequireFractionalBits(fractionalBits);

        // checked does not cover a shift, which would drop the high bits silently.
        return new FixedPoint(checked(value * (1L << fractionalBits)), fractionalBits);
    }

    /// <summary>Converts a double to the format, rounding to the nearest raw unit.</summary>
    /// <param name="value">The real value.</param>
    /// <param name="fractionalBits">The number of fractional bits.</param>
    /// <returns>The nearest representable value.</returns>
    public static FixedPoint FromDouble(double value, int fractionalBits)
    {
        RequireFractionalBits(fractionalBits);
        var scale = 1L << fractionalBits;
        var scaled = Math.Round(value * scale, MidpointRounding.AwayFromZero);
        return new FixedPoint(checked((long)scaled), fractionalBits);
    }

    /// <summary>Converts the value to a double.</summary>
    /// <returns>The real value <see cref="Raw"/> / 2^<see cref="FractionalBits"/>.</returns>
    public double ToDouble() => Raw / (double)(1L << FractionalBits);

    /// <summary>Adds two values of the same format, throwing on overflow.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>Their sum.</returns>
    public static FixedPoint Add(FixedPoint left, FixedPoint right)
    {
        RequireSameFormat(left, right);
        return new FixedPoint(checked(left.Raw + right.Raw), left.FractionalBits);
    }

    /// <summary>Subtracts two values of the same format, throwing on overflow.</summary>
    /// <param name="left">The minuend.</param>
    /// <param name="right">The subtrahend.</param>
    /// <returns>Their difference.</returns>
    public static FixedPoint Subtract(FixedPoint left, FixedPoint right)
    {
        RequireSameFormat(left, right);
        return new FixedPoint(checked(left.Raw - right.Raw), left.FractionalBits);
    }

    /// <summary>Negates a value, throwing on overflow.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Its additive inverse.</returns>
    public static FixedPoint Negate(FixedPoint value) => new(checked(-value.Raw), value.FractionalBits);

    /// <summary>Multiplies two values of the same format, truncating toward zero.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>The truncated product.</returns>
    public static FixedPoint Multiply(FixedPoint left, FixedPoint right)
    {
        RequireSameFormat(left, right);
        Int128 product = (Int128)left.Raw * right.Raw;
        var scale = (Int128)1 << left.FractionalBits;
        return new FixedPoint(checked((long)(product / scale)), left.FractionalBits);
    }

    /// <summary>Divides two values of the same format, truncating toward zero.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor.</param>
    /// <returns>The truncated quotient.</returns>
    /// <exception cref="DivideByZeroException"><paramref name="right"/> is zero.</exception>
    public static FixedPoint Divide(FixedPoint left, FixedPoint right)
    {
        RequireSameFormat(left, right);

        if (right.Raw == 0)
        {
            throw new DivideByZeroException("A fixed-point value cannot divide by zero.");
        }

        Int128 scaled = ((Int128)left.Raw << left.FractionalBits) / right.Raw;
        return new FixedPoint(checked((long)scaled), left.FractionalBits);
    }

    /// <summary>Adds two values of the same format.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>Their sum.</returns>
    public static FixedPoint operator +(FixedPoint left, FixedPoint right) => Add(left, right);

    /// <summary>Subtracts two values of the same format.</summary>
    /// <param name="left">The minuend.</param>
    /// <param name="right">The subtrahend.</param>
    /// <returns>Their difference.</returns>
    public static FixedPoint operator -(FixedPoint left, FixedPoint right) => Subtract(left, right);

    /// <summary>Negates a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Its additive inverse.</returns>
    public static FixedPoint operator -(FixedPoint value) => Negate(value);

    /// <summary>Multiplies two values of the same format, truncating toward zero.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>The truncated product.</returns>
    public static FixedPoint operator *(FixedPoint left, FixedPoint right) => Multiply(left, right);

    /// <summary>Divides two values of the same format, truncating toward zero.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor.</param>
    /// <returns>The truncated quotient.</returns>
    public static FixedPoint operator /(FixedPoint left, FixedPoint right) => Divide(left, right);

    private static void RequireFractionalBits(int fractionalBits)
    {
        if (fractionalBits < 0 || fractionalBits > MaxFractionalBits)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fractionalBits),
                fractionalBits,
                $"Fractional bits must be between 0 and {MaxFractionalBits}.");
        }
    }

    private static void RequireSameFormat(FixedPoint left, FixedPoint right)
    {
        if (left.FractionalBits != right.FractionalBits)
        {
            throw new ArgumentException("Fixed-point operands must share the same fractional bit count.", nameof(right));
        }
    }
}
