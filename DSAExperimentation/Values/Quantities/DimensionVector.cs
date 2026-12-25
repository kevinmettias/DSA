using DSAExperimentation.Operations.Modules;

namespace DSAExperimentation.Values.Quantities;

// A physical dimension as the exponent vector of the seven SI base dimensions: the free abelian
// group Z^7 written as an IModule over the integer ring, where Combine multiplies dimensions,
// Invert inverts one, and Scale raises a dimension to an integer power. Dimensional analysis is
// this module witness; units themselves stay a notation over it.
/// <summary>A dimension as the exponent vector of the seven SI base dimensions.</summary>
/// <param name="Length">The metre exponent.</param>
/// <param name="Mass">The kilogram exponent.</param>
/// <param name="Time">The second exponent.</param>
/// <param name="Current">The ampere exponent.</param>
/// <param name="Temperature">The kelvin exponent.</param>
/// <param name="Amount">The mole exponent.</param>
/// <param name="LuminousIntensity">The candela exponent.</param>
public readonly record struct DimensionVector(
    int Length,
    int Mass,
    int Time,
    int Current,
    int Temperature,
    int Amount,
    int LuminousIntensity) : IModule<DimensionVector, long>
{
    /// <summary>The dimensionless vector, the module's additive identity.</summary>
    public static DimensionVector Identity => default;

    /// <summary>The metre dimension.</summary>
    public static DimensionVector LengthUnit => new(1, 0, 0, 0, 0, 0, 0);

    /// <summary>The kilogram dimension.</summary>
    public static DimensionVector MassUnit => new(0, 1, 0, 0, 0, 0, 0);

    /// <summary>The second dimension.</summary>
    public static DimensionVector TimeUnit => new(0, 0, 1, 0, 0, 0, 0);

    /// <summary>The ampere dimension.</summary>
    public static DimensionVector CurrentUnit => new(0, 0, 0, 1, 0, 0, 0);

    /// <summary>The kelvin dimension.</summary>
    public static DimensionVector TemperatureUnit => new(0, 0, 0, 0, 1, 0, 0);

    /// <summary>The mole dimension.</summary>
    public static DimensionVector AmountUnit => new(0, 0, 0, 0, 0, 1, 0);

    /// <summary>The candela dimension.</summary>
    public static DimensionVector LuminousIntensityUnit => new(0, 0, 0, 0, 0, 0, 1);

    /// <summary>The velocity dimension, length over time.</summary>
    public static DimensionVector Velocity => LengthUnit / TimeUnit;

    /// <summary>The force dimension, mass times acceleration.</summary>
    public static DimensionVector Force => MassUnit * LengthUnit / (TimeUnit * TimeUnit);

    /// <summary>Multiplies two dimensions, adding their exponents.</summary>
    /// <param name="left">One dimension.</param>
    /// <param name="right">The other dimension.</param>
    /// <returns>Their product.</returns>
    public static DimensionVector Combine(DimensionVector left, DimensionVector right) =>
        new(
            left.Length + right.Length,
            left.Mass + right.Mass,
            left.Time + right.Time,
            left.Current + right.Current,
            left.Temperature + right.Temperature,
            left.Amount + right.Amount,
            left.LuminousIntensity + right.LuminousIntensity);

    /// <summary>Inverts a dimension, negating its exponents.</summary>
    /// <param name="value">The dimension.</param>
    /// <returns>Its reciprocal.</returns>
    public static DimensionVector Invert(DimensionVector value) =>
        new(
            -value.Length,
            -value.Mass,
            -value.Time,
            -value.Current,
            -value.Temperature,
            -value.Amount,
            -value.LuminousIntensity);

    /// <summary>Raises a dimension to an integer power, multiplying its exponents.</summary>
    /// <param name="value">The dimension.</param>
    /// <param name="scalar">The integer exponent.</param>
    /// <returns>The scaled exponents.</returns>
    public static DimensionVector Scale(DimensionVector value, long scalar) =>
        new(
            checked((int)(value.Length * scalar)),
            checked((int)(value.Mass * scalar)),
            checked((int)(value.Time * scalar)),
            checked((int)(value.Current * scalar)),
            checked((int)(value.Temperature * scalar)),
            checked((int)(value.Amount * scalar)),
            checked((int)(value.LuminousIntensity * scalar)));

    /// <summary>Multiplies two dimensions, adding their exponents.</summary>
    /// <param name="left">One dimension.</param>
    /// <param name="right">The other dimension.</param>
    /// <returns>Their product.</returns>
    public static DimensionVector operator *(DimensionVector left, DimensionVector right) => Combine(left, right);

    /// <summary>Divides one dimension by another, subtracting exponents.</summary>
    /// <param name="left">The dividend dimension.</param>
    /// <param name="right">The divisor dimension.</param>
    /// <returns>The quotient.</returns>
    public static DimensionVector operator /(DimensionVector left, DimensionVector right) =>
        Combine(left, Invert(right));
}
