using System.Numerics;
using DSAExperimentation.Transformations.RealFunctions.Quadrature;

namespace DSAExperimentation.Transformations.ComplexFunctions;

/// <summary>An integral of a complex function along a path.</summary>
/// <param name="Value">The integral.</param>
/// <param name="Error">By how much a coarser estimate differs from it.</param>
/// <param name="Evaluations">How often the function was looked at.</param>
/// <param name="HasConverged">Whether the error is as small as asked.</param>
public readonly record struct ComplexIntegral(Complex Value, double Error, int Evaluations, bool HasConverged);

// Round a circle on and near which a function is differentiable, the plain mean over evenly spaced points converges
// geometrically: every power of z that the points can tell apart is integrated exactly, and the rest shrink with the
// distance to the nearest singularity (Trefethen and Weideman, 2014). By Cauchy's theorem the integral is then 2πi times
// what the poles inside leave, so one path tells of everything within.
/// <summary>Integrals of complex functions along paths.</summary>
public static class ContourIntegral
{
    private const double UsualTolerance = 1e-12;
    private const int FirstPoints = 16;
    private const int MostPoints = 1 << 20;

    /// <summary>Integrates once round a circle, against the clock.</summary>
    /// <param name="function">The function, without a singularity on the circle.</param>
    /// <param name="center">The middle of the circle.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="tolerance">How small to make the error, as a part of the function's size on the circle times its radius.</param>
    /// <returns>The integral.</returns>
    public static ComplexIntegral AroundCircle(Func<Complex, Complex> function, Complex center, double radius, double tolerance = UsualTolerance)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        var (sum, size) = Sum(0, FirstPoints);
        var points = FirstPoints;
        var mean = sum / points;
        var error = double.PositiveInfinity;

        while (!(error <= tolerance * size / points) && points < MostPoints)
        {
            // The points already used, and those halfway between them.
            var (between, sizeBetween) = Sum(0.5, points);
            (sum, size, points) = (sum + between, size + sizeBetween, 2 * points);
            (error, mean) = ((mean - (sum / points)).Magnitude, sum / points);
        }

        var turn = 2 * Math.PI * Complex.ImaginaryOne;

        return new(turn * mean, 2 * Math.PI * error, points, error <= tolerance * size / points);

        (Complex Sum, double Size) Sum(double offset, int count)
        {
            var (total, magnitudes) = (Complex.Zero, 0.0);

            for (var index = 0; index < count; index++)
            {
                var spoke = Complex.FromPolarCoordinates(radius, 2 * Math.PI * (index + offset) / count);
                var value = function(center + spoke) * spoke;
                total += value;
                magnitudes += value.Magnitude;
            }

            return (total, magnitudes);
        }
    }

    /// <summary>Integrates along straight lines from corner to corner.</summary>
    /// <param name="function">The function, without a singularity on the lines.</param>
    /// <param name="corners">The corners, two or more; the first again at the end for a closed path.</param>
    /// <param name="tolerance">How small to make the error on each line, as a part of its integral or as it is.</param>
    /// <returns>The integral.</returns>
    public static ComplexIntegral Along(Func<Complex, Complex> function, IReadOnlyList<Complex> corners, double tolerance = UsualTolerance)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(corners);
        ArgumentOutOfRangeException.ThrowIfLessThan(corners.Count, 2, nameof(corners));
        var whole = new ComplexIntegral(0, 0, 0, HasConverged: true);

        foreach (var (from, to) in corners.Zip(corners.Skip(1)))
        {
            var real = AdaptiveQuadrature.Integrate(at => (function(from + (at * (to - from))) * (to - from)).Real, 0, 1, tolerance);
            var imaginary = AdaptiveQuadrature.Integrate(at => (function(from + (at * (to - from))) * (to - from)).Imaginary, 0, 1, tolerance);
            whole = new(
                whole.Value + new Complex(real.Value, imaginary.Value), whole.Error + real.Error + imaginary.Error,
                whole.Evaluations + real.Evaluations + imaginary.Evaluations, whole.HasConverged && real.HasConverged && imaginary.HasConverged);
        }

        return whole;
    }

    /// <summary>Finds the sum of the residues at the poles inside a circle.</summary>
    /// <param name="function">The function, without a singularity on the circle.</param>
    /// <param name="center">The middle of the circle; for the residue at one pole, the pole.</param>
    /// <param name="radius">Its radius.</param>
    /// <returns>The integral round the circle, over 2πi.</returns>
    public static ComplexIntegral Residue(Func<Complex, Complex> function, Complex center, double radius)
    {
        var integral = AroundCircle(function, center, radius);

        return integral with { Value = integral.Value / (2 * Math.PI * Complex.ImaginaryOne), Error = integral.Error / (2 * Math.PI) };
    }
}
