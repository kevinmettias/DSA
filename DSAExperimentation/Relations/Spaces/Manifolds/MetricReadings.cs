using System.Runtime.InteropServices;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

/// <summary>What every metric can be asked at a point given in doubles.</summary>
public static class MetricReadings
{
    /// <summary>The value of a component.</summary>
    /// <param name="metric">The metric.</param>
    /// <param name="first">The first tensor index.</param>
    /// <param name="second">The second tensor index.</param>
    /// <param name="point">The coordinates of the point.</param>
    /// <returns>The component g_ij.</returns>
    public static double ValueAt(this IRiemannianMetric metric, int first, int second, params ReadOnlySpan<double> point)
    {
        ArgumentNullException.ThrowIfNull(metric);

        return metric.Component(first, second, MemoryMarshal.Cast<double, RealNumber>(point)).Value;
    }

    /// <summary>The inner product of two directions.</summary>
    /// <param name="metric">The metric.</param>
    /// <param name="point">The point they start from.</param>
    /// <param name="left">The first direction.</param>
    /// <param name="right">The second direction.</param>
    /// <returns>The sum of g_ij left_i right_j.</returns>
    /// <exception cref="ArgumentException">A vector or the point has fewer coordinates than the manifold.</exception>
    public static double Inner(
        this IRiemannianMetric metric, ReadOnlySpan<double> point, ReadOnlySpan<double> left, ReadOnlySpan<double> right)
    {
        ArgumentNullException.ThrowIfNull(metric);
        var dimension = metric.Dimension;

        if (point.Length < dimension || left.Length < dimension || right.Length < dimension)
        {
            throw new ArgumentException($"The point and the directions must have all {dimension} coordinates.");
        }

        var sum = 0.0;

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                sum += metric.ValueAt(first, second, point) * left[first] * right[second];
            }
        }

        return sum;
    }
}
