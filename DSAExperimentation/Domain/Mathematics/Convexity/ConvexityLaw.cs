namespace DSAExperimentation.Domain.Mathematics.Convexity;

// Checkable convexity laws over finite samples: midpoint closure for a set, and midpoint convexity
// f((x+y)/2) <= (f(x)+f(y))/2 for a function. The Legendre-Fenchel conjugate is the finite supremum
// definition sup_x (y*x - f(x)) over a supplied grid, the discrete witness of the dual pairing.
/// <summary>Finite convexity law checks and the Legendre-Fenchel conjugate.</summary>
public static class ConvexityLaw
{
    private const double Tolerance = 1e-9;

    /// <summary>Checks midpoint closure for every pair of supplied points that the set contains.</summary>
    /// <typeparam name="TVector">The point type.</typeparam>
    /// <param name="set">The convex set.</param>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when every midpoint stays contained.</returns>
    public static bool IsConvexSet<TVector>(IConvexSet<TVector> set, IReadOnlyList<TVector> samples)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentNullException.ThrowIfNull(samples);

        foreach (var left in samples)
        {
            if (!set.Contains(left))
            {
                continue;
            }

            foreach (var right in samples)
            {
                if (set.Contains(right) && !set.Contains(set.Midpoint(left, right)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks midpoint convexity for every pair of supplied real sample points.</summary>
    /// <param name="function">The function.</param>
    /// <param name="samples">The finite sample points.</param>
    /// <returns>True when f((x+y)/2) ≤ (f(x)+f(y))/2 throughout.</returns>
    public static bool IsConvex(IConvexFunction<double> function, IReadOnlyList<double> samples)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(samples);

        foreach (var left in samples)
        {
            foreach (var right in samples)
            {
                var midpoint = function.Evaluate((left + right) / 2.0);
                var average = (function.Evaluate(left) + function.Evaluate(right)) / 2.0;

                if (midpoint > average + Tolerance)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Computes the finite Legendre-Fenchel conjugate at a slope over a sample grid.</summary>
    /// <param name="function">The primal function.</param>
    /// <param name="slope">The dual variable y.</param>
    /// <param name="grid">The finite grid of x points.</param>
    /// <returns>sup_x (y*x - f(x)) over the grid.</returns>
    public static double FenchelConjugate(IConvexFunction<double> function, double slope, IReadOnlyList<double> grid)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(grid);
        var maximum = double.NegativeInfinity;

        foreach (var point in grid)
        {
            maximum = Math.Max(maximum, slope * point - function.Evaluate(point));
        }

        return maximum;
    }
}
