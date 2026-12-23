namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>Angles and conformal-equivalence checks for U51 Riemannian metrics.</summary>
public static class ConformalEquivalence
{
    private const double Tolerance = 1e-9;

    /// <summary>Computes the angle between two tangent vectors at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The base point.</param>
    /// <param name="left">The first tangent vector.</param>
    /// <param name="right">The second tangent vector.</param>
    /// <returns>The angle in radians.</returns>
    public static double Angle(IRiemannianMetric metric, double[] point, double[] left, double[] right)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var dimension = metric.Dimension;

        if (left.Length < dimension || right.Length < dimension || point.Length < dimension)
        {
            throw new ArgumentException("Vectors and point must cover the metric dimension.");
        }

        var inner = Inner(metric, point, left, right);
        var leftSquared = Inner(metric, point, left, left);
        var rightSquared = Inner(metric, point, right, right);

        if (leftSquared <= 0.0 || rightSquared <= 0.0)
        {
            throw new ArgumentException("The angle needs nonzero tangent vectors.");
        }

        var cosine = Math.Clamp(inner / Math.Sqrt(leftSquared * rightSquared), -1.0, 1.0);
        return Math.Acos(cosine);
    }

    /// <summary>Says whether two metrics differ at a point by a positive scalar factor.</summary>
    /// <param name="left">The first metric.</param>
    /// <param name="right">The second metric.</param>
    /// <param name="point">The point to compare at.</param>
    /// <param name="tolerance">The absolute tolerance for component comparison.</param>
    /// <returns>True when right = λ left for some λ &gt; 0 at the point.</returns>
    public static bool IsConformal(IRiemannianMetric left, IRiemannianMetric right, double[] point, double tolerance = Tolerance)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ArgumentNullException.ThrowIfNull(point);

        if (left.Dimension != right.Dimension)
        {
            return false;
        }

        var scale = double.NaN;

        for (var first = 0; first < left.Dimension; first++)
        {
            for (var second = 0; second < left.Dimension; second++)
            {
                var leftValue = left.Component(first, second, point);
                var rightValue = right.Component(first, second, point);

                if (Math.Abs(leftValue) <= tolerance)
                {
                    if (Math.Abs(rightValue) > tolerance)
                    {
                        return false;
                    }

                    continue;
                }

                var ratio = rightValue / leftValue;

                if (double.IsNaN(scale))
                {
                    scale = ratio;
                }
                else if (Math.Abs(ratio - scale) > tolerance)
                {
                    return false;
                }
            }
        }

        return !double.IsNaN(scale) && scale > 0.0;
    }

    private static double Inner(IRiemannianMetric metric, double[] point, double[] left, double[] right)
    {
        var sum = 0.0;

        for (var first = 0; first < metric.Dimension; first++)
        {
            for (var second = 0; second < metric.Dimension; second++)
            {
                sum += metric.Component(first, second, point) * left[first] * right[second];
            }
        }

        return sum;
    }
}
