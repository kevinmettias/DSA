using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

/// <summary>The forces between a fluid and what it streams past or through.</summary>
public static class MovingFluids
{
    /// <summary>How fast the lift of a thin wing grows with its angle, for each radian.</summary>
    public const double LiftSlope = Math.Tau;

    /// <summary>The pressure that a stream gains where it is stopped.</summary>
    /// <param name="density">The density of the fluid.</param>
    /// <param name="speed">The speed of the stream.</param>
    /// <returns>The pressure.</returns>
    public static Quantity<Pressure, double> DynamicPressure(Quantity<Density, double> density, Quantity<Velocity, double> speed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(density.Value, nameof(density));

        return 0.5 * (density * speed * speed);
    }

    /// <summary>The force of a stream on something of a given shape: the lift, or the drag.</summary>
    /// <param name="density">The density of the fluid.</param>
    /// <param name="speed">The speed of the stream.</param>
    /// <param name="area">The area that the coefficient was measured for.</param>
    /// <param name="coefficient">The number that stands for the shape.</param>
    /// <returns>The force.</returns>
    public static Quantity<Force, double> ForceOn(
        Quantity<Density, double> density, Quantity<Velocity, double> speed, Quantity<Area, double> area, double coefficient)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(area.Value, nameof(area));

        return coefficient * (DynamicPressure(density, speed) * area);
    }

    /// <summary>The coefficient of the lift of a thin wing that is not bent, at a small angle.</summary>
    /// <param name="angle">The angle between the wing and the stream.</param>
    /// <returns>The coefficient.</returns>
    public static double ThinWingLift(Quantity<Angle, double> angle) => LiftSlope * (angle / Units.Radian);

    // The layers of a fluid that moves slowly slide along each other, the one at the wall stands still, and the one in the
    // middle is the fastest. So twice the radius lets 16 times as much through.
    /// <summary>What a round pipe lets through for each difference in pressure, while the fluid moves without eddies.</summary>
    /// <param name="radius">The inner radius of the pipe.</param>
    /// <param name="length">The length of the pipe.</param>
    /// <param name="viscosity">How strongly the fluid resists being sheared.</param>
    /// <returns>The conductance.</returns>
    public static Quantity<HydraulicConductance, double> PipeConductance(
        Quantity<Length, double> radius, Quantity<Length, double> length, Quantity<Viscosity, double> viscosity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(radius.Value, nameof(radius));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length.Value, nameof(length));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(viscosity.Value, nameof(viscosity));
        var square = radius * radius;

        return Math.PI / 8.0 * (square * (square / length) / viscosity);
    }

    /// <summary>How much stronger the motion of a fluid is than its friction. Streams with the same number look alike.</summary>
    /// <param name="density">The density of the fluid.</param>
    /// <param name="speed">The speed of the stream.</param>
    /// <param name="size">The size of what it streams through or past.</param>
    /// <param name="viscosity">The viscosity of the fluid.</param>
    /// <returns>Reynolds' number.</returns>
    public static double ReynoldsNumber(
        Quantity<Density, double> density, Quantity<Velocity, double> speed, Quantity<Length, double> size, Quantity<Viscosity, double> viscosity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(viscosity.Value, nameof(viscosity));

        return density * speed * size / viscosity;
    }

    // The ground throws back what sinks to it, which doubles what is found there.
    /// <summary>The density on the ground, straight down the wind, of what a chimney gives off.</summary>
    /// <param name="emission">How much the chimney gives off.</param>
    /// <param name="wind">The speed of the wind.</param>
    /// <param name="width">How far the plume has spread sideways, as a standard deviation.</param>
    /// <param name="height">How far it has spread up and down, as a standard deviation.</param>
    /// <param name="chimney">The height at which the plume begins.</param>
    /// <returns>The density.</returns>
    public static Quantity<Density, double> PlumeDensity(
        Quantity<MassFlow, double> emission, Quantity<Velocity, double> wind,
        Quantity<Length, double> width, Quantity<Length, double> height, Quantity<Length, double> chimney)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(emission.Value, nameof(emission));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wind.Value, nameof(wind));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width.Value, nameof(width));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height.Value, nameof(height));

        var deviations = chimney / height;
        return Math.Exp(-0.5 * deviations * deviations) / Math.PI * (emission / (width * height * wind));
    }
}
