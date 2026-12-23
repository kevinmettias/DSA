namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>General-relativity relations: Schwarzschild radius and gravitational time dilation.</summary>
public static class GeneralRelativityModels
{
    private const double GravitationalConstant = 6.67430e-11;
    private const double SpeedOfLight = 299_792_458.0;

    /// <summary>The Schwarzschild radius r_s = 2GM/c².</summary>
    /// <param name="massKilograms">The gravitating mass in kilograms.</param>
    /// <returns>The Schwarzschild radius in metres.</returns>
    public static double SchwarzschildRadius(double massKilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(massKilograms);
        return 2.0 * GravitationalConstant * massKilograms / (SpeedOfLight * SpeedOfLight);
    }

    /// <summary>The gravitational time-dilation factor √(1 − r_s/r).</summary>
    /// <param name="radius">The observer radius r.</param>
    /// <param name="schwarzschildRadius">The Schwarzschild radius r_s.</param>
    /// <returns>The factor multiplying proper time at infinity.</returns>
    public static double GravitationalTimeDilationFactor(double radius, double schwarzschildRadius)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        if (schwarzschildRadius < 0.0 || schwarzschildRadius >= radius)
        {
            throw new ArgumentOutOfRangeException(nameof(schwarzschildRadius));
        }

        return Math.Sqrt(1.0 - (schwarzschildRadius / radius));
    }

    /// <summary>The gravitational redshift ratio 1/√(1 − r_s/r).</summary>
    /// <param name="radius">The emission radius r.</param>
    /// <param name="schwarzschildRadius">The Schwarzschild radius r_s.</param>
    /// <returns>The wavelength stretch factor observed at infinity.</returns>
    public static double GravitationalRedshift(double radius, double schwarzschildRadius) =>
        1.0 / GravitationalTimeDilationFactor(radius, schwarzschildRadius);
}
