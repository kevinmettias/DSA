namespace DSAExperimentation.Domain.Science.Astronomy;

/// <summary>Astronomy facts: Kepler's third law, circular orbital speed, Hubble's law and Stefan-Boltzmann.</summary>
public static class AstronomyFacts
{
    private const double GravitationalConstant = 6.67430e-11;
    private const double SolarMassKilograms = 1.98847e30;
    private const double AstronomicalUnitMetres = 1.495978707e11;
    private const double StefanBoltzmann = 5.670374419e-8;

    /// <summary>Kepler's third law period T = √(a³ / M) in years for semi-major axis a in AU and M in solar masses.</summary>
    /// <param name="semiMajorAxisAu">The semi-major axis in AU.</param>
    /// <param name="centralMassSolarMasses">The central mass in solar masses.</param>
    /// <returns>The orbital period in years.</returns>
    public static double KeplerPeriodYears(double semiMajorAxisAu, double centralMassSolarMasses)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(semiMajorAxisAu);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(centralMassSolarMasses);
        return Math.Sqrt(semiMajorAxisAu * semiMajorAxisAu * semiMajorAxisAu / centralMassSolarMasses);
    }

    /// <summary>The circular orbital speed √(GM/r).</summary>
    /// <param name="centralMassKilograms">The central mass in kilograms.</param>
    /// <param name="radiusMetres">The orbital radius in metres.</param>
    /// <returns>The orbital speed in metres per second.</returns>
    public static double CircularOrbitalSpeed(double centralMassKilograms, double radiusMetres)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(centralMassKilograms);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radiusMetres);
        return Math.Sqrt(GravitationalConstant * centralMassKilograms / radiusMetres);
    }

    /// <summary>Earth's circular orbital speed around the Sun at 1 AU.</summary>
    /// <returns>The speed in metres per second.</returns>
    public static double EarthOrbitalSpeed() =>
        CircularOrbitalSpeed(SolarMassKilograms, AstronomicalUnitMetres);

    /// <summary>Hubble's law recession speed H₀·d in km/s for distance d in Mpc and H₀ in km/s/Mpc.</summary>
    /// <param name="distanceMpc">The distance in megaparsecs.</param>
    /// <param name="hubbleConstant">H₀ in km/s/Mpc.</param>
    /// <returns>The recession speed in km/s.</returns>
    public static double HubbleRecessionSpeed(double distanceMpc, double hubbleConstant = 70.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(distanceMpc);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hubbleConstant);
        return hubbleConstant * distanceMpc;
    }

    /// <summary>The black-body luminosity 4πR²σT⁴ of a spherical star.</summary>
    /// <param name="radiusMetres">The stellar radius in metres.</param>
    /// <param name="temperatureKelvin">The effective temperature in kelvin.</param>
    /// <returns>The luminosity in watts.</returns>
    public static double Luminosity(double radiusMetres, double temperatureKelvin)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radiusMetres);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(temperatureKelvin);
        return 4.0 * Math.PI * radiusMetres * radiusMetres * StefanBoltzmann
            * Math.Pow(temperatureKelvin, 4.0);
    }
}
