using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Transformations.LinearMaps.Fourier;

namespace DSAExperimentation.Transformations.ComplexFunctions;

// The coefficients of a function's power series are its Fourier coefficients on a circle, so one transform gives them
// all (Lyness and Moler, 1967). Differences of values on a line would lose half the digits at the first derivative and
// all of them by the tenth; round a circle nothing cancels, provided that the circle is about as large as the
// series allows, since the coefficient of the k-th power is known to one part of radius^k. Powers that the points cannot
// tell apart are added to one another, so there are twice as many points each time until that no longer shows.
/// <summary>The power series of a function known by its values.</summary>
public static class PowerSeries
{
    private const int FewestPoints = 32;
    private const int MostPoints = 1 << 20;

    // What rounding leaves of a transform, as a part of the largest value that went into it.
    private const double Settled = 8 * Binary64.MachineEpsilon;

    /// <summary>Finds the first coefficients of a function's series.</summary>
    /// <param name="function">The function, differentiable on the circle and inside it.</param>
    /// <param name="center">Where the series is about.</param>
    /// <param name="radius">The radius of the circle on which to look at the function: well inside the nearest singularity.</param>
    /// <param name="count">How many coefficients.</param>
    /// <returns>The coefficients, that of the constant first: the k-th derivative over k factorial.</returns>
    /// <exception cref="InvalidOperationException">The coefficients did not settle: there is a singularity on the circle, or as good as.</exception>
    public static Complex[] Of(Func<Complex, Complex> function, Complex center, double radius, int count)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        var points = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(FewestPoints, count));
        var (coefficients, _) = OnTheCircle(points);

        while (points < MostPoints)
        {
            var before = coefficients;
            points *= 2;
            (coefficients, var largest) = OnTheCircle(points);

            if (before.Zip(coefficients, (last, now) => (now - last).Magnitude).Max() <= Settled * largest)
            {
                return [.. coefficients.Select((value, power) => value / Math.Pow(radius, power))];
            }
        }

        throw new InvalidOperationException("The coefficients did not settle.");

        // The coefficients in units of the radius, and the largest value they came from.
        (Complex[] Coefficients, double Largest) OnTheCircle(int pointCount)
        {
            Complex[] values = [.. Enumerable.Range(0, pointCount).Select(index => function(center + Complex.FromPolarCoordinates(radius, 2 * Math.PI * index / pointCount)))];

            return ([.. FastFourierTransform.Forward(values).Take(count).Select(value => value / pointCount)], values.Max(value => value.Magnitude));
        }
    }
}
