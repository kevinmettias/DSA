namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>Finsler norm laws: positivity in every direction but 0, positive homogeneity and the triangle inequality.</summary>
public static class FinslerNormLaws
{
    private const double Tolerance = 1e-9;

    /// <summary>Checks the triangle inequality at a base point over the supplied directions.</summary>
    /// <param name="metric">The Finsler metric.</param>
    /// <param name="point">The base point.</param>
    /// <param name="directions">The finite set of tangent directions.</param>
    /// <returns>True when ‖u+v‖ ≤ ‖u‖+‖v‖ for every pair.</returns>
    public static bool SatisfiesTriangleInequality(
        IFinslerMetric metric,
        double[] point,
        IReadOnlyList<double[]> directions)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(directions);

        foreach (var left in directions)
        {
            foreach (var right in directions)
            {
                if (left.Length != right.Length)
                {
                    return false;
                }

                var sum = new double[left.Length];

                for (var index = 0; index < sum.Length; index++)
                {
                    sum[index] = left[index] + right[index];
                }

                var leftNorm = metric.Norm(point, left);
                var rightNorm = metric.Norm(point, right);

                if (!(metric.Norm(point, sum) <= (leftNorm + rightNorm) * (1.0 + Tolerance)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks positivity, definiteness and positive homogeneity.</summary>
    /// <param name="metric">The Finsler metric.</param>
    /// <param name="point">The base point.</param>
    /// <param name="directions">The finite set of tangent directions.</param>
    /// <param name="scales">The nonnegative scaling factors to check.</param>
    /// <returns>True when the norm laws hold.</returns>
    public static bool IsPositivelyHomogeneous(
        IFinslerMetric metric,
        double[] point,
        IReadOnlyList<double[]> directions,
        IReadOnlyList<double> scales)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(directions);
        ArgumentNullException.ThrowIfNull(scales);

        foreach (var direction in directions)
        {
            var norm = metric.Norm(point, direction);
            var isZero = direction.All(component => component == 0.0);

            if (isZero ? norm != 0.0 : !(norm > 0.0))
            {
                return false;
            }

            foreach (var scale in scales)
            {
                if (scale < 0)
                {
                    return false;
                }

                var scaled = direction.Select(component => component * scale).ToArray();
                var scaledNorm = metric.Norm(point, scaled);

                if (!(Math.Abs(scaledNorm - (scale * norm)) <= Tolerance * scale * norm))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks positivity, positive homogeneity and the triangle inequality together.</summary>
    /// <param name="metric">The Finsler metric.</param>
    /// <param name="point">The base point.</param>
    /// <param name="directions">The finite set of tangent directions.</param>
    /// <param name="scales">The nonnegative scaling factors.</param>
    /// <returns>True when every Finsler norm law holds.</returns>
    public static bool SatisfiesNormLaws(
        IFinslerMetric metric,
        double[] point,
        IReadOnlyList<double[]> directions,
        IReadOnlyList<double> scales) =>
        IsPositivelyHomogeneous(metric, point, directions, scales)
        && SatisfiesTriangleInequality(metric, point, directions);
}
