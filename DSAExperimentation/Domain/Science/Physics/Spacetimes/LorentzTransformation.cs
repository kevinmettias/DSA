using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Physics.Spacetimes;

// A speed comes in only as a share of the speed of light, and a length only as the time that light takes along it. So the
// laws hold in any units, and there is no constant to pass in.
/// <summary>How times, lengths and velocities look to someone who moves.</summary>
public static class LorentzTransformation
{
    /// <summary>How many times longer a moving clock takes for each second.</summary>
    /// <param name="velocity">How fast it moves, slower than light.</param>
    /// <returns>1 at rest, and more without limit toward the speed of light.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The velocity is that of light or more.</exception>
    public static double LorentzFactor(Quantity<Velocity, double> velocity)
    {
        var share = velocity / DefinedConstants.SpeedOfLight;
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(Math.Abs(share), 1.0, nameof(velocity));

        return 1.0 / Math.Sqrt(1.0 - (share * share));
    }

    /// <summary>When an event happens for the one who moves.</summary>
    /// <param name="time">When it happens for the one at rest.</param>
    /// <param name="position">Where it happens for the one at rest.</param>
    /// <param name="velocity">How fast the other moves.</param>
    /// <returns>The time.</returns>
    public static Quantity<Duration, double> TransformTime(
        Quantity<Duration, double> time, Quantity<Length, double> position, Quantity<Velocity, double> velocity) =>
        LorentzFactor(velocity) * (time - (velocity / DefinedConstants.SpeedOfLight * (position / DefinedConstants.SpeedOfLight)));

    /// <summary>Where an event happens for the one who moves.</summary>
    /// <param name="position">Where it happens for the one at rest.</param>
    /// <param name="time">When it happens for the one at rest.</param>
    /// <param name="velocity">How fast the other moves.</param>
    /// <returns>The place.</returns>
    public static Quantity<Length, double> TransformPosition(
        Quantity<Length, double> position, Quantity<Duration, double> time, Quantity<Velocity, double> velocity) =>
        LorentzFactor(velocity) * (position - (velocity * time));

    /// <summary>How long something takes for the one it moves past.</summary>
    /// <param name="properTime">How long it takes by its own clock.</param>
    /// <param name="velocity">How fast it moves.</param>
    /// <returns>The duration.</returns>
    public static Quantity<Duration, double> DilatedTime(Quantity<Duration, double> properTime, Quantity<Velocity, double> velocity) =>
        LorentzFactor(velocity) * properTime;

    /// <summary>How long something is, along its motion, for the one it moves past.</summary>
    /// <param name="properLength">How long it is at rest.</param>
    /// <param name="velocity">How fast it moves.</param>
    /// <returns>The length.</returns>
    public static Quantity<Length, double> ContractedLength(Quantity<Length, double> properLength, Quantity<Velocity, double> velocity) =>
        properLength / LorentzFactor(velocity);

    /// <summary>How fast something moves that is thrown forward from something moving.</summary>
    /// <param name="first">How fast the thrower moves.</param>
    /// <param name="second">How fast it leaves the thrower.</param>
    /// <returns>The velocity, below that of light when both are.</returns>
    public static Quantity<Velocity, double> AddVelocities(Quantity<Velocity, double> first, Quantity<Velocity, double> second) =>
        (first + second) / (1.0 + (first / DefinedConstants.SpeedOfLight * (second / DefinedConstants.SpeedOfLight)));

    /// <summary>The square of the separation of two events, which is the same for everyone.</summary>
    /// <param name="time">The time between them.</param>
    /// <param name="position">The length between them.</param>
    /// <returns>Positive when one can be the cause of the other, and 0 along a ray of light.</returns>
    public static Quantity<Area, double> IntervalSquared(Quantity<Duration, double> time, Quantity<Length, double> position)
    {
        var travelled = DefinedConstants.SpeedOfLight * time;

        return (travelled * travelled) - (position * position);
    }
}
