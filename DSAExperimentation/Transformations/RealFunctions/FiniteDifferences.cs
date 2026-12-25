using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.RealFunctions;

// The slope between two points on either side is off by the square of their distance times the third
// derivative, and by rounding over the distance. The two are equal, and their sum least, near the cube root of the
// roundoff, which leaves about ten digits. Dual numbers give a derivative without either error where the function
// can be written for them.
/// <summary>Derivatives of functions known only by their values.</summary>
public static class FiniteDifferences
{
    private static readonly double RelativeStep = Math.Cbrt(Binary64.MachineEpsilon);

    /// <summary>Approximates the derivative of a function of one variable.</summary>
    /// <param name="function">The function.</param>
    /// <param name="at">The point.</param>
    /// <returns>The derivative.</returns>
    public static double Slope(Func<double, double> function, double at)
    {
        ArgumentNullException.ThrowIfNull(function);
        var (before, after) = Around(at);

        return (function(after) - function(before)) / (after - before);
    }

    /// <summary>Approximates the derivatives of a function of many variables with many values.</summary>
    /// <param name="function">The function, which must not keep or change its argument.</param>
    /// <param name="at">The point.</param>
    /// <returns>The derivatives, value i by variable j at (i, j).</returns>
    public static double[,] Slopes(Func<double[], double[]> function, IReadOnlyList<double> at)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(at);
        var point = at.ToArray();
        double[,]? slopes = null;

        for (var column = 0; column < point.Length; column++)
        {
            var (before, after) = Around(point[column]);
            point[column] = after;
            var above = function(point).ToArray();
            point[column] = before;
            var below = function(point);
            point[column] = at[column];
            slopes ??= new double[above.Length, point.Length];

            for (var row = 0; row < above.Length; row++)
            {
                slopes[row, column] = (above[row] - below[row]) / (after - before);
            }
        }

        return slopes ?? new double[0, 0];
    }

    // The two points as rounding leaves them, so that their distance is exact.
    private static (double Before, double After) Around(double at)
    {
        var step = RelativeStep * Math.Max(1, Math.Abs(at));

        return (at - step, at + step);
    }
}
