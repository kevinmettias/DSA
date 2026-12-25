using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// The further from rest, the stronger the pull back. The pull for each length and each mass is the square of a rate, and that
// rate is all there is to know about the motion. A mass on a spring has it from its stiffness, a coil with a capacitor
// from their two sizes, and a planet from the pull and the size of its orbit.
/// <summary>The motion of whatever is pulled back in proportion to its distance from rest.</summary>
public static class HarmonicMotion
{
    /// <summary>How fast the motion goes on, in radians for each second.</summary>
    /// <param name="pull">The acceleration back for each length away from rest.</param>
    /// <returns>The rate.</returns>
    public static Quantity<Rate, double> RateOf(Quantity<RateSquared, double> pull)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pull.Value, nameof(pull));

        return pull.SquareRoot();
    }

    /// <summary>How long one swing there and back takes, which does not depend on how wide it is.</summary>
    /// <param name="pull">The acceleration back for each length away from rest.</param>
    /// <returns>The time.</returns>
    public static Quantity<Duration, double> Period(Quantity<RateSquared, double> pull) => Math.Tau / RateOf(pull);

    /// <summary>The damping as a share of the least damping with which nothing swings.</summary>
    /// <param name="damping">The force for each velocity.</param>
    /// <param name="stiffness">The force for each length away from rest.</param>
    /// <param name="mass">The mass that swings.</param>
    /// <returns>Below 1 the mass swings while it comes to rest, and from 1 on it does not.</returns>
    public static double DampingRatio(Quantity<Damping, double> damping, Quantity<Stiffness, double> stiffness, Quantity<Mass, double> mass) =>
        damping * RateOf(stiffness / mass) / (2.0 * stiffness);

    /// <summary>The acceleration of a mass on a spring that is slowed by its motion.</summary>
    /// <param name="displacement">How far the mass is from rest.</param>
    /// <param name="velocity">How fast it moves.</param>
    /// <param name="stiffness">The force for each length away from rest.</param>
    /// <param name="damping">The force for each velocity.</param>
    /// <param name="mass">The mass.</param>
    /// <returns>The acceleration.</returns>
    public static Quantity<Acceleration, double> AccelerationAt(
        Quantity<Length, double> displacement, Quantity<Velocity, double> velocity,
        Quantity<Stiffness, double> stiffness, Quantity<Damping, double> damping, Quantity<Mass, double> mass)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass.Value, nameof(mass));

        return -((stiffness * displacement) + (damping * velocity)) / mass;
    }
}
