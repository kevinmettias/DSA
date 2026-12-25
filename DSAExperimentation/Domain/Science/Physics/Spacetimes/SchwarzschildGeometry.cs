using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Physics.Spacetimes;

/// <summary>What a heavy body that does not turn does to the space and the time around it.</summary>
public static class SchwarzschildGeometry
{
    /// <summary>The distance from which light no longer gets away.</summary>
    /// <param name="centre">The gravitational parameter of the body.</param>
    /// <returns>The radius.</returns>
    public static Quantity<Length, double> SchwarzschildRadius(Quantity<GravitationalParameter, double> centre)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(centre.Value, nameof(centre));

        return 2.0 * (centre / (DefinedConstants.SpeedOfLight * DefinedConstants.SpeedOfLight));
    }

    /// <summary>How fast a clock near the body runs, beside one far away.</summary>
    /// <param name="distance">How far the clock is from the centre.</param>
    /// <param name="schwarzschildRadius">The body's Schwarzschild radius.</param>
    /// <returns>A share from 0 at that radius up to 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The clock is not outside the radius.</exception>
    public static double GravitationalTimeDilationFactor(Quantity<Length, double> distance, Quantity<Length, double> schwarzschildRadius)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(schwarzschildRadius.Value, nameof(schwarzschildRadius));
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(distance.Value, schwarzschildRadius.Value, nameof(distance));

        return Math.Sqrt(1.0 - (schwarzschildRadius / distance));
    }

    /// <summary>How many times longer the waves of a light are far away than where it is sent from.</summary>
    /// <param name="distance">How far the light's source is from the centre.</param>
    /// <param name="schwarzschildRadius">The body's Schwarzschild radius.</param>
    /// <returns>1 or more.</returns>
    public static double GravitationalRedshift(Quantity<Length, double> distance, Quantity<Length, double> schwarzschildRadius) =>
        1.0 / GravitationalTimeDilationFactor(distance, schwarzschildRadius);
}
