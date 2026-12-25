using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Quantities;

// Since 2019 the SI defines its units by fixing these numbers, so they are exact and no measurement changes them. What
// was measured is in MeasuredConstants, and no law reads it: a law is given what was measured as an argument.
/// <summary>The constants that are exact because the units are defined by them.</summary>
public static class DefinedConstants
{
    /// <summary>The speed of light.</summary>
    public static Quantity<Velocity, double> SpeedOfLight { get; } = new(299_792_458.0);

    /// <summary>Planck's constant, the energy of a photon for each time its wave repeats in a second.</summary>
    public static Quantity<Action, double> Planck { get; } = new(6.62607015e-34);

    /// <summary>The charge of a proton.</summary>
    public static Quantity<Charge, double> ElementaryCharge { get; } = new(1.602176634e-19);

    /// <summary>Boltzmann's constant, the energy that goes with a kelvin for one particle.</summary>
    public static Quantity<HeatCapacity, double> Boltzmann { get; } = new(1.380649e-23);

    /// <summary>Avogadro's constant.</summary>
    public static Quantity<ParticlesPerAmount, double> Avogadro { get; } = new(6.02214076e23);

    /// <summary>The gas constant, which is Boltzmann's for a mole of particles.</summary>
    public static Quantity<MolarHeatCapacity, double> MolarGas { get; } = Boltzmann * Avogadro;

    /// <summary>The weight of each mass at the Earth's surface, by agreement.</summary>
    public static Quantity<Acceleration, double> StandardGravity { get; } = new(9.80665);
}
