namespace DSAExperimentation.Values.Numbers.DualNumbers;

// A double under the contract of smooth functions, with nothing added: evaluating over it gives the value alone.
/// <summary>A real number as a smooth number without an infinitesimal part.</summary>
/// <param name="Value">The number.</param>
public readonly record struct RealNumber(double Value) : ISmoothNumber<RealNumber>
{
    /// <inheritdoc/>
    public static int Depth => 0;

    /// <inheritdoc/>
    public static RealNumber Zero => default;

    /// <inheritdoc/>
    public static RealNumber One => new(1);

    /// <summary>The rounding of one sum, relative to the sum of the sizes.</summary>
    public static double AddRoundoff => RoundingError.Unit<double>();

    /// <summary>The rounding of one product, relative to the product of the sizes.</summary>
    public static double MultiplyRoundoff => RoundingError.Unit<double>();

    /// <summary>Reads a double.</summary>
    /// <param name="value">The double.</param>
    public static implicit operator RealNumber(double value) => new(value);

    /// <summary>Gives the double back.</summary>
    /// <param name="number">The number.</param>
    public static implicit operator double(RealNumber number) => number.Value;

    /// <inheritdoc/>
    public static RealNumber FromInteger(long value) => new(value);

    /// <inheritdoc/>
    public static RealNumber Add(RealNumber left, RealNumber right) => new(left.Value + right.Value);

    /// <inheritdoc/>
    public static RealNumber Subtract(RealNumber left, RealNumber right) => new(left.Value - right.Value);

    /// <inheritdoc/>
    public static RealNumber Multiply(RealNumber left, RealNumber right) => new(left.Value * right.Value);

    /// <inheritdoc/>
    public static RealNumber Divide(RealNumber dividend, RealNumber divisor) => new(dividend.Value / divisor.Value);

    /// <inheritdoc/>
    public static RealNumber Sin(RealNumber angle) => new(Math.Sin(angle.Value));

    /// <inheritdoc/>
    public static RealNumber Cos(RealNumber angle) => new(Math.Cos(angle.Value));

    /// <inheritdoc/>
    public static RealNumber Exp(RealNumber value) => new(Math.Exp(value.Value));

    /// <inheritdoc/>
    public static RealNumber Log(RealNumber value) => new(Math.Log(value.Value));

    /// <inheritdoc/>
    public static RealNumber Sqrt(RealNumber value) => new(Math.Sqrt(value.Value));

    /// <inheritdoc/>
    public static RealNumber Atan2(RealNumber y, RealNumber x) => new(Math.Atan2(y.Value, x.Value));
}
