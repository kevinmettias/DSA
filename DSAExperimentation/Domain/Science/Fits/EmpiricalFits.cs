using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Fits;

// These are curves drawn through measurements. Their numbers follow from nothing, their units do not come out, and they hold
// only where was measured. So they are kept apart from the laws, and each reads its quantities in the units it was fitted in.
/// <summary>Formulas that describe measurements without explaining them.</summary>
public static class EmpiricalFits
{
    /// <summary>The energy of an earthquake, after Gutenberg and Richter.</summary>
    /// <param name="magnitude">The magnitude.</param>
    /// <returns>The energy of its waves.</returns>
    public static Quantity<Energy, double> SeismicEnergy(double magnitude) => Math.Pow(10.0, (1.5 * magnitude) + 4.8) * Units.Joule;

    /// <summary>How much more energy the Earth keeps because of carbon dioxide, after Myhre and others, 1998.</summary>
    /// <param name="ratio">The concentration as a multiple of the one before industry.</param>
    /// <returns>The energy for each area and time.</returns>
    public static Quantity<EnergyFlux, double> CarbonDioxideForcing(double ratio)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ratio);

        return 5.35 * Math.Log(ratio) * (Units.Watt / Units.SquareMetre);
    }

    /// <summary>The surface of a human body, after Du Bois and Du Bois, 1916.</summary>
    /// <param name="height">The height of the person.</param>
    /// <param name="mass">The mass of the person.</param>
    /// <returns>The area.</returns>
    public static Quantity<Area, double> BodySurface(Quantity<Length, double> height, Quantity<Mass, double> mass)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height.Value, nameof(height));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass.Value, nameof(mass));

        return 0.007184 * Math.Pow(height / Units.Centimetre, 0.725) * Math.Pow(mass / Units.Kilogram, 0.425) * Units.SquareMetre;
    }
}
