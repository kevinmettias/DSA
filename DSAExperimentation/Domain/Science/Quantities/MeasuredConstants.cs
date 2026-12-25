using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Quantities;

// The first three are CODATA's recommended values of 2022, with their uncertainties. The others describe the Sun and the
// Earth, which vary by more than they are measured to, so the uncertainty given is that of using one number for them.
/// <summary>The constants that are known from measurement.</summary>
public static class MeasuredConstants
{
    /// <summary>Newton's constant of gravitation, the least well known of the constants.</summary>
    public static Measured<GravitationalCoupling> Gravitation { get; } = new(new(6.67430e-11), 2.2e-5);

    /// <summary>The mass of an electron.</summary>
    public static Measured<Mass> ElectronMass { get; } = new(9.1093837139e-31 * Units.Kilogram, 3.1e-10);

    /// <summary>What it takes to pull the electron off a hydrogen atom with an infinitely heavy nucleus.</summary>
    public static Measured<Energy> RydbergEnergy { get; } = new(13.605693122990 * Units.ElectronVolt, 1.1e-12);

    /// <summary>The mass of the Sun.</summary>
    public static Measured<Mass> SolarMass { get; } = new(1.98847e30 * Units.Kilogram, 5e-5);

    /// <summary>The Earth's radius, as one number for a body that is flatter at the poles.</summary>
    public static Measured<Length> EarthRadius { get; } = new(6371.0 * Units.Kilometre, 2e-3);

    /// <summary>The sunlight that reaches the Earth's distance.</summary>
    public static Measured<EnergyFlux> SolarFlux { get; } = new(new(1361.0), 1e-3);
}
