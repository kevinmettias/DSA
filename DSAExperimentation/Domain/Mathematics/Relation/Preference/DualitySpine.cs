namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite cost/profit/expenditure and convex-set support-function dualities.</summary>
public static class DualitySpine
{
    /// <summary>Profit as the Legendre-Fenchel conjugate of cost c(q)=q²/2.</summary>
    /// <param name="price">The output price p.</param>
    /// <returns>The profit-maximizing value p²/2.</returns>
    public static double ProfitFromQuadraticCost(double price) => price * price / 2.0;

    /// <summary>The expenditure function dual to linear utility u·q at price p.</summary>
    /// <param name="utility">The utility target u.</param>
    /// <param name="price">The price p.</param>
    /// <returns>The minimum expenditure p·u.</returns>
    public static double Expenditure(double utility, double price) => utility * price;

    /// <summary>The support function max_{x∈S} x·d of a finite convex set.</summary>
    /// <param name="points">The finite point set.</param>
    /// <param name="directionX">The direction x component.</param>
    /// <param name="directionY">The direction y component.</param>
    /// <returns>The maximum dot product.</returns>
    public static double SupportFunction(
        IReadOnlyList<(double X, double Y)> points, double directionX, double directionY)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (points.Count == 0)
        {
            throw new ArgumentException("At least one point is required.", nameof(points));
        }

        var best = double.NegativeInfinity;
        foreach (var (x, y) in points)
        {
            best = Math.Max(best, (x * directionX) + (y * directionY));
        }

        return best;
    }
}
