namespace DSAExperimentation.Domain.Science.Astronomy;

/// <summary>Finite stellar and cosmological relations.</summary>
public static class AstrophysicsModels
{
    /// <summary>The Stefan-Boltzmann constant in W·m⁻²·K⁻⁴.</summary>
    public static double StefanBoltzmann => 5.670374419e-8;

    /// <summary>The Wien displacement constant in m·K.</summary>
    public static double WienConstant => 2.897771955e-3;

    /// <summary>The bolometric luminosity 4πR²σT⁴.</summary>
    /// <param name="radiusMeters">The stellar radius in meters.</param>
    /// <param name="effectiveTemperatureKelvin">The effective temperature in kelvin.</param>
    /// <returns>The luminosity in watts.</returns>
    public static double Luminosity(double radiusMeters, double effectiveTemperatureKelvin)
    {
        if (radiusMeters <= 0 || effectiveTemperatureKelvin <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radiusMeters));
        }

        return 4 * Math.PI * radiusMeters * radiusMeters * StefanBoltzmann
            * Math.Pow(effectiveTemperatureKelvin, 4);
    }

    /// <summary>The Wien peak wavelength b/T.</summary>
    /// <param name="temperatureKelvin">The absolute temperature, positive.</param>
    /// <returns>The peak wavelength in meters.</returns>
    public static double WienPeakWavelength(double temperatureKelvin)
    {
        if (temperatureKelvin <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(temperatureKelvin));
        }

        return WienConstant / temperatureKelvin;
    }

    /// <summary>The low-redshift Hubble recession velocity H0·d.</summary>
    /// <param name="distanceMegaparsecs">The distance in megaparsecs.</param>
    /// <param name="hubbleConstant">The Hubble constant in km/s/Mpc.</param>
    /// <returns>The recession velocity in km/s.</returns>
    public static double HubbleVelocity(double distanceMegaparsecs, double hubbleConstant = 70.0)
    {
        if (distanceMegaparsecs < 0 || hubbleConstant <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceMegaparsecs));
        }

        return distanceMegaparsecs * hubbleConstant;
    }
}
