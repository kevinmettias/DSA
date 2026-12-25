using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Earth;

/// <summary>A place on a sphere.</summary>
/// <param name="Latitude">The angle north of the equator.</param>
/// <param name="Longitude">The angle east of the meridian that is counted from.</param>
public readonly record struct GeographicPosition(Quantity<Angle, double> Latitude, Quantity<Angle, double> Longitude)
{
    // The straight formula, with the cosine of the angle, loses every digit for places that are close together. This one works
    // with half of the angle, whose sine does not come near 1 for them.
    /// <summary>The angle between two places, as seen from the centre. Times the radius it is the shortest way along the sphere.</summary>
    /// <param name="other">The other place.</param>
    /// <returns>The angle.</returns>
    public Quantity<Angle, double> AngleTo(GeographicPosition other)
    {
        var square = SquareOfHalfSine(other.Latitude - Latitude)
            + (Math.Cos(Latitude / Units.Radian) * Math.Cos(other.Latitude / Units.Radian) * SquareOfHalfSine(other.Longitude - Longitude));

        return 2.0 * Math.Asin(Math.Min(1.0, Math.Sqrt(square))) * Units.Radian;
    }

    private static double SquareOfHalfSine(Quantity<Angle, double> angle)
    {
        var sine = Math.Sin(angle / Units.Radian / 2.0);
        return sine * sine;
    }
}
