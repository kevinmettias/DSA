namespace DSAExperimentation.Domain.Science.Earth;

/// <summary>Zero-dimensional energy-balance climate relations.</summary>
public static class EnergyBalanceClimate
{
    /// <summary>The Stefan-Boltzmann constant in W·m⁻²·K⁻⁴.</summary>
    public static double StefanBoltzmann => 5.670374419e-8;

    /// <summary>The zero-dimensional equilibrium temperature (S(1−α)/(4σ))^(1/4).</summary>
    /// <param name="albedo">The planetary albedo in [0, 1).</param>
    /// <param name="solarConstant">The solar constant in W·m⁻².</param>
    /// <returns>The equilibrium temperature in kelvin.</returns>
    public static double EquilibriumTemperature(
        double albedo, double solarConstant = 1361.0)
    {
        if (double.IsNaN(albedo) || albedo < 0 || albedo >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(albedo));
        }

        if (double.IsNaN(solarConstant) || solarConstant <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(solarConstant));
        }

        return Math.Pow(solarConstant * (1 - albedo) / (4 * StefanBoltzmann), 0.25);
    }

    /// <summary>The logarithmic CO2 radiative forcing 5.35 ln(C/C0) in W·m⁻².</summary>
    /// <param name="concentrationPpm">The CO2 concentration in ppm, positive.</param>
    /// <param name="referencePpm">The reference concentration in ppm, positive.</param>
    /// <returns>The radiative forcing.</returns>
    public static double CarbonDioxideForcing(
        double concentrationPpm, double referencePpm = 278.0)
    {
        if (concentrationPpm <= 0 || referencePpm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(concentrationPpm));
        }

        return 5.35 * Math.Log(concentrationPpm / referencePpm);
    }
}
