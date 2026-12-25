using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// Waves from neighbouring sources arrive together where one has come a whole number of wavelengths further than the other. The
// slits of a grating, the two edges of one slit and the planes of a crystal are such sources, and only the way that the one
// wave goes further differs. At a surface between two media, the waves have to agree along the surface, which bends them.
/// <summary>The directions in which waves go on.</summary>
public static class WaveAngles
{
    // The first dark ring of a round opening is at 1.22 wavelengths for each diameter: the first zero of a Bessel function, over π.
    private const double RoundOpening = 1.22;

    /// <summary>The angle, from straight on, at which waves from two sources differ by whole wavelengths.</summary>
    /// <param name="wavelength">The wavelength.</param>
    /// <param name="separation">The distance between the sources. For the edges of one slit it is dark there, and for two slits bright.</param>
    /// <param name="order">By how many wavelengths they differ.</param>
    /// <returns>The angle.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The waves differ by less than that in every direction.</exception>
    public static Quantity<Angle, double> Interference(Quantity<Length, double> wavelength, Quantity<Length, double> separation, int order = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength.Value, nameof(wavelength));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(separation.Value, nameof(separation));
        ArgumentOutOfRangeException.ThrowIfNegative(order);

        return AngleWithSine(order * (wavelength / separation), nameof(wavelength));
    }

    /// <summary>The angle, from the planes of a crystal, at which they throw waves back together.</summary>
    /// <param name="wavelength">The wavelength.</param>
    /// <param name="spacing">The distance between the planes, which the wave goes on the way in and on the way out.</param>
    /// <param name="order">By how many wavelengths the waves from neighbouring planes differ.</param>
    /// <returns>The angle.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The waves differ by less than that in every direction.</exception>
    public static Quantity<Angle, double> CrystalReflection(Quantity<Length, double> wavelength, Quantity<Length, double> spacing, int order = 1) =>
        Interference(wavelength, 2.0 * spacing, order);

    /// <summary>The distance between bright lines on a far screen behind two slits.</summary>
    /// <param name="wavelength">The wavelength.</param>
    /// <param name="separation">The distance between the slits.</param>
    /// <param name="distance">How far the screen is.</param>
    /// <returns>The distance between neighbouring lines, as long as it is small beside that to the screen.</returns>
    public static Quantity<Length, double> LineSpacing(
        Quantity<Length, double> wavelength, Quantity<Length, double> separation, Quantity<Length, double> distance)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(separation.Value, nameof(separation));

        return wavelength / separation * distance;
    }

    /// <summary>The least angle between two points that a round opening still shows as two.</summary>
    /// <param name="wavelength">The wavelength.</param>
    /// <param name="diameter">The diameter of the opening.</param>
    /// <returns>The angle.</returns>
    public static Quantity<Angle, double> Resolution(Quantity<Length, double> wavelength, Quantity<Length, double> diameter)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wavelength.Value, nameof(wavelength));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(diameter.Value, nameof(diameter));

        return RoundOpening * (wavelength / diameter) * Units.Radian;
    }

    /// <summary>The direction of a wave behind the surface between two media.</summary>
    /// <param name="firstIndex">How many times slower than in empty space light is before the surface.</param>
    /// <param name="incident">The angle of the wave before the surface, from the line that stands upright on it.</param>
    /// <param name="secondIndex">How many times slower light is behind the surface.</param>
    /// <returns>The angle behind it, from the same line.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The surface throws all of the light back.</exception>
    public static Quantity<Angle, double> Refraction(double firstIndex, Quantity<Angle, double> incident, double secondIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(firstIndex);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(secondIndex);

        return AngleWithSine(firstIndex * Math.Sin(incident / Units.Radian) / secondIndex, nameof(incident));
    }

    // Light goes the same way back. So this is where light arrives that came in flat along the surface.
    /// <summary>The angle from which on a surface throws all of the light back into the slower medium.</summary>
    /// <param name="slowIndex">How many times slower than in empty space light is before the surface.</param>
    /// <param name="fastIndex">The same behind it, and no more.</param>
    /// <returns>The angle, from the line that stands upright on the surface.</returns>
    public static Quantity<Angle, double> CriticalAngle(double slowIndex, double fastIndex) => Refraction(fastIndex, 90.0 * Units.Degree, slowIndex);

    private static Quantity<Angle, double> AngleWithSine(double sine, string argument) => Math.Abs(sine) <= 1.0
        ? Math.Asin(sine) * Units.Radian
        : throw new ArgumentOutOfRangeException(argument, "No wave goes on in any direction.");
}
