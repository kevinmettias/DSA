using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

/// <summary>How far solid things give way to a force and come back.</summary>
public static class ElasticBodies
{
    /// <summary>The stiffness of a rod that is pulled along its length.</summary>
    /// <param name="modulus">The pressure that would double the length of the material.</param>
    /// <param name="section">The area of the rod's cross-section.</param>
    /// <param name="length">The length of the rod.</param>
    /// <returns>The force for each length that the rod is stretched by.</returns>
    public static Quantity<Stiffness, double> RodStiffness(
        Quantity<Pressure, double> modulus, Quantity<Area, double> section, Quantity<Length, double> length)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length.Value, nameof(length));

        return modulus * section / length;
    }

    /// <summary>How far the free end of a beam sinks that is held at the other end.</summary>
    /// <param name="load">The force on the free end.</param>
    /// <param name="length">The length of the beam.</param>
    /// <param name="modulus">The pressure that would double the length of the material.</param>
    /// <param name="secondMoment">How the cross-section resists bending.</param>
    /// <returns>The distance.</returns>
    public static Quantity<Length, double> CantileverDeflection(
        Quantity<Force, double> load, Quantity<Length, double> length, Quantity<Pressure, double> modulus, Quantity<SecondMomentOfArea, double> secondMoment)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length.Value, nameof(length));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(modulus.Value, nameof(modulus));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(secondMoment.Value, nameof(secondMoment));

        // The load over the modulus is the section that the load alone would double in length.
        var stretched = load / modulus;
        return length * length * length / (3.0 * (secondMoment / stretched));
    }
}
