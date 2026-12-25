using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// A rocket pushes against what it throws out, and throws it at the same speed however fast it goes itself. So each speed
// gained costs a share of what is left of the mass, and the speed comes out as a logarithm.
/// <summary>The motion of whatever throws out its own mass.</summary>
public static class Rockets
{
    /// <summary>How fast the exhaust leaves an engine.</summary>
    /// <param name="specificImpulse">How long the engine carries the weight that its fuel has on the ground.</param>
    /// <returns>The speed.</returns>
    public static Quantity<Velocity, double> ExhaustSpeed(Quantity<Duration, double> specificImpulse) =>
        DefinedConstants.StandardGravity * specificImpulse;

    /// <summary>The speed that a rocket gains.</summary>
    /// <param name="exhaust">How fast the exhaust leaves it.</param>
    /// <param name="before">Its mass with the fuel.</param>
    /// <param name="after">Its mass without.</param>
    /// <returns>The speed.</returns>
    /// <exception cref="ArgumentException">The rocket is not lighter afterwards.</exception>
    public static Quantity<Velocity, double> SpeedGained(
        Quantity<Velocity, double> exhaust, Quantity<Mass, double> before, Quantity<Mass, double> after)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(exhaust.Value, nameof(exhaust));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(after.Value, nameof(after));
        if (before <= after)
        {
            throw new ArgumentException("A rocket is lighter once its fuel is gone.", nameof(before));
        }

        return Math.Log(before / after) * exhaust;
    }

    /// <summary>The thrust as a multiple of the weight on the ground.</summary>
    /// <param name="thrust">The force of the engine.</param>
    /// <param name="mass">The mass of the rocket.</param>
    /// <returns>More than 1 when it can lift itself.</returns>
    public static double ThrustToWeight(Quantity<Force, double> thrust, Quantity<Mass, double> mass)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass.Value, nameof(mass));

        return thrust / (mass * DefinedConstants.StandardGravity);
    }
}
