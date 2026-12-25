using DSAExperimentation.Transformations.LinearMaps.Factorizations;

namespace DSAExperimentation.Transformations.RealFunctions.Roots;

/// <summary>Where Newton's method for many equations stopped.</summary>
/// <param name="Values">The unknowns.</param>
/// <param name="Steps">How many steps led to them.</param>
/// <param name="Residual">The largest of the functions there, by magnitude.</param>
/// <param name="HasConverged">Whether the last step was as short as asked.</param>
public readonly record struct SystemRoot(IReadOnlyList<double> Values, int Steps, double Residual, bool HasConverged);

// With many unknowns there is no bracket, and nothing short of luck guarantees a root. The tangent maps are
// solved for the step, which is taken whole when it lowers the sum of squares and else halved until it does;
// it always can, since the step points downhill. The method may still stop at a place where the sum of squares is
// lowest without being 0, and says so.
/// <summary>Solves as many equations as unknowns, none of them linear, from a starting point.</summary>
public static class NewtonSystem
{
    private const double UsualTolerance = 1e-12;
    private const int UsualMostSteps = 100;
    private const int MostHalvings = 40;

    // How much of the fall that the tangents promise has to come true.
    private const double EnoughOfTheFall = 1e-4;

    /// <summary>Solves with derivatives found by differences.</summary>
    /// <param name="function">The functions that are all to be 0; it must not keep or change its argument.</param>
    /// <param name="start">Where to begin.</param>
    /// <returns>Where the method stopped.</returns>
    public static SystemRoot Solve(Func<double[], double[]> function, IReadOnlyList<double> start) =>
        Solve(function, point => FiniteDifferences.Slopes(function, point), start);

    /// <summary>Solves with given derivatives.</summary>
    /// <param name="function">The functions that are all to be 0; it must not keep or change its argument.</param>
    /// <param name="slopes">Their derivatives, function i by unknown j at (i, j).</param>
    /// <param name="start">Where to begin.</param>
    /// <param name="tolerance">How short the last step has to be, for each unit of the unknowns' size and one more.</param>
    /// <param name="mostSteps">The most steps.</param>
    /// <returns>Where the method stopped.</returns>
    public static SystemRoot Solve(
        Func<double[], double[]> function, Func<double[], double[,]> slopes, IReadOnlyList<double> start,
        double tolerance = UsualTolerance, int mostSteps = UsualMostSteps)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(slopes);
        ArgumentNullException.ThrowIfNull(start);
        var point = start.ToArray();
        var values = function(point);
        var hasConverged = values.All(value => value == 0);
        var steps = 0;

        while (!hasConverged && steps < mostSteps)
        {
            var tangents = LuFactorization.Of(slopes(point));

            if (tangents.IsSingular)
            {
                break;
            }

            var step = new double[point.Length];
            tangents.Solve(values, step);
            var isShort = step.Max(Math.Abs) <= tolerance * (1 + point.Max(Math.Abs));

            if (Descend(function, point, values, step) is not var (next, nextValues))
            {
                // So near a root that rounding hides the fall, or nowhere near one.
                hasConverged = isShort;
                break;
            }

            (point, values, hasConverged) = (next, nextValues, isShort);
            steps++;
        }

        return new(point, steps, values.Select(Math.Abs).DefaultIfEmpty(0).Max(), hasConverged);
    }

    private static (double[] Point, double[] Values)? Descend(Func<double[], double[]> function, double[] point, double[] values, double[] step)
    {
        var height = SumOfSquares(values);
        var share = 1.0;

        for (var halving = 0; halving < MostHalvings; halving++, share /= 2)
        {
            double[] next = [.. point.Select((value, index) => value - (share * step[index]))];
            var nextValues = function(next);

            // Along the step the sum of squares starts to fall at twice its own height.
            if (SumOfSquares(nextValues) <= (1 - (2 * EnoughOfTheFall * share)) * height)
            {
                return (next, nextValues);
            }
        }

        return null;
    }

    private static double SumOfSquares(double[] values) => values.Sum(value => value * value);
}
