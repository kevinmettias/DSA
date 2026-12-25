using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Quantities;

// The quantities that the others are made from: the SI's, without the luminous intensity that no law here uses, and the
// angle. The SI counts an angle as a plain number, and then the work done by a force and the torque of a force have one
// unit, as a frequency and an angular velocity do. With the angle as a base quantity the units tell these apart too.

/// <summary>How long something is.</summary>
[BaseQuantity("m")]
public readonly partial struct Length
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.LengthUnit;
}

/// <summary>How hard something is to accelerate.</summary>
[BaseQuantity("kg")]
public readonly partial struct Mass
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.MassUnit;
}

/// <summary>How long something takes.</summary>
[BaseQuantity("s")]
public readonly partial struct Duration
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.TimeUnit;
}

/// <summary>How much charge passes in a time.</summary>
[BaseQuantity("A")]
public readonly partial struct Current
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.CurrentUnit;
}

/// <summary>How hot something is, from absolute zero.</summary>
[BaseQuantity("K")]
public readonly partial struct Temperature
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.TemperatureUnit;
}

/// <summary>How many particles there are, counted in moles.</summary>
[BaseQuantity("mol")]
public readonly partial struct Amount
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.AmountUnit;
}

/// <summary>How far something is turned. The SI gives it no dimension.</summary>
[BaseQuantity("rad")]
public readonly partial struct Angle
{
    /// <inheritdoc/>
    public static DimensionVector Dimension => DimensionVector.Identity;
}
