using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// A pull that falls with the square of the distance. Only the product of the constant of gravitation and the mass at the
// centre comes in, and that product is known far better than either.
/// <summary>The motion of a small body around a heavy one.</summary>
public static class Orbits
{
    /// <summary>How fast a body goes round in a circle.</summary>
    /// <param name="centre">The gravitational parameter of the heavy body.</param>
    /// <param name="radius">The distance between the bodies.</param>
    /// <returns>The speed.</returns>
    public static Quantity<Velocity, double> CircularSpeed(Quantity<GravitationalParameter, double> centre, Quantity<Length, double> radius) =>
        SpeedAt(centre, radius, radius);

    // The energy of the orbit stays the same on the way round, and the semi-major axis alone fixes it.
    /// <summary>How fast a body moves at a place on its orbit.</summary>
    /// <param name="centre">The gravitational parameter of the heavy body.</param>
    /// <param name="distance">The distance between the bodies at the place.</param>
    /// <param name="semiMajorAxis">Half of the length of the orbit.</param>
    /// <returns>The speed.</returns>
    /// <exception cref="ArgumentException">No orbit of that length comes that far out.</exception>
    public static Quantity<Velocity, double> SpeedAt(
        Quantity<GravitationalParameter, double> centre, Quantity<Length, double> distance, Quantity<Length, double> semiMajorAxis)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(centre.Value, nameof(centre));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(distance.Value, nameof(distance));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(semiMajorAxis.Value, nameof(semiMajorAxis));
        if (distance > 2.0 * semiMajorAxis)
        {
            throw new ArgumentException("An orbit reaches no further out than its whole length.", nameof(distance));
        }

        return ((2.0 * (centre / distance)) - (centre / semiMajorAxis)).SquareRoot();
    }

    /// <summary>How long a body takes to go round once, which depends on the length of the orbit and not on its shape.</summary>
    /// <param name="centre">The gravitational parameter of the heavy body.</param>
    /// <param name="semiMajorAxis">Half of the length of the orbit.</param>
    /// <returns>The time.</returns>
    public static Quantity<Duration, double> Period(Quantity<GravitationalParameter, double> centre, Quantity<Length, double> semiMajorAxis)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(centre.Value, nameof(centre));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(semiMajorAxis.Value, nameof(semiMajorAxis));

        return HarmonicMotion.Period(centre / (semiMajorAxis * semiMajorAxis * semiMajorAxis));
    }

    // The way is half of an ellipse that touches both circles. The body speeds up to leave the one and again to stay on the other.
    /// <summary>The change of speed that it takes to move from a circle to a wider one.</summary>
    /// <param name="centre">The gravitational parameter of the heavy body.</param>
    /// <param name="inner">The radius of the circle to leave.</param>
    /// <param name="outer">The radius of the circle to reach.</param>
    /// <returns>Both changes together.</returns>
    /// <exception cref="ArgumentException">The second circle is the narrower one.</exception>
    public static Quantity<Velocity, double> TransferSpeed(
        Quantity<GravitationalParameter, double> centre, Quantity<Length, double> inner, Quantity<Length, double> outer)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inner.Value, nameof(inner));
        if (outer < inner)
        {
            throw new ArgumentException("The circle to reach is no narrower than the one to leave.", nameof(outer));
        }

        var axis = 0.5 * (inner + outer);
        return SpeedAt(centre, inner, axis) - CircularSpeed(centre, inner)
            + (CircularSpeed(centre, outer) - SpeedAt(centre, outer, axis));
    }
}
