using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// Everything here follows from one length, the one that light travels while a quantum of the thermal energy oscillates once.
// So the constants of Stefan and Boltzmann and of Wien are not typed in: they come out of the defined constants.
/// <summary>The light that a black body gives off because it is warm.</summary>
public static class ThermalRadiation
{
    // The integral of x³ / (eˣ − 1) over all x is π⁴ / 15. Two directions of polarization and half a sphere of ways out
    // make it 2π⁵ / 15.
    private const double AllFrequencies = 2.0 * Math.PI * Math.PI * Math.PI * Math.PI * Math.PI / 15.0;

    // The x at which x⁵ / (eˣ − 1) is largest: the solution of x = 5 · (1 − e⁻ˣ).
    private const double StrongestWavelength = 4.965114231744276;

    /// <summary>How much energy leaves a surface.</summary>
    /// <param name="temperature">The temperature of the surface.</param>
    /// <returns>The energy for each area and time. It grows with the fourth power of the temperature.</returns>
    public static Quantity<EnergyFlux, double> Flux(Quantity<Temperature, double> temperature)
    {
        var length = ThermalWavelength(temperature);
        var energy = DefinedConstants.Boltzmann * temperature;

        return AllFrequencies * (energy * (energy / DefinedConstants.Planck) / (length * length));
    }

    /// <summary>The temperature of a surface that gives off so much energy.</summary>
    /// <param name="flux">The energy for each area and time.</param>
    /// <returns>The temperature.</returns>
    public static Quantity<Temperature, double> TemperatureOf(Quantity<EnergyFlux, double> flux)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(flux.Value, nameof(flux));

        return Math.Sqrt(Math.Sqrt(flux / Flux(Units.Kelvin))) * Units.Kelvin;
    }

    /// <summary>The power of a whole sphere, such as a star.</summary>
    /// <param name="radius">The radius of the sphere.</param>
    /// <param name="temperature">The temperature of its surface.</param>
    /// <returns>The power.</returns>
    public static Quantity<Power, double> Luminosity(Quantity<Length, double> radius, Quantity<Temperature, double> temperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius.Value, nameof(radius));

        return 4.0 * Math.PI * (radius * radius) * Flux(temperature);
    }

    /// <summary>The wavelength at which a warm body shines most.</summary>
    /// <param name="temperature">The temperature.</param>
    /// <returns>The wavelength.</returns>
    public static Quantity<Length, double> PeakWavelength(Quantity<Temperature, double> temperature) =>
        ThermalWavelength(temperature) / StrongestWavelength;

    // A planet catches light on a disc and gives it off from a sphere, which has four times the area.
    /// <summary>The temperature at which a turning planet gives off as much as it catches.</summary>
    /// <param name="sunlight">The light that arrives, for each area that faces it.</param>
    /// <param name="albedo">The share that is thrown back.</param>
    /// <returns>The temperature, without the warming by an atmosphere.</returns>
    public static Quantity<Temperature, double> EquilibriumTemperature(Quantity<EnergyFlux, double> sunlight, double albedo)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sunlight.Value, nameof(sunlight));
        ArgumentOutOfRangeException.ThrowIfNegative(albedo);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(albedo, 1.0);

        return TemperatureOf((1.0 - albedo) / 4.0 * sunlight);
    }

    private static Quantity<Length, double> ThermalWavelength(Quantity<Temperature, double> temperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(temperature.Value, nameof(temperature));

        return DefinedConstants.SpeedOfLight / (DefinedConstants.Boltzmann * temperature / DefinedConstants.Planck);
    }
}
