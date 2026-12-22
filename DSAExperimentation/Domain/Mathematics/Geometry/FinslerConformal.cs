using DSAExperimentation.Domain.Mathematics.Differential;

namespace DSAExperimentation.Domain.Mathematics.Geometry;

// Finsler geometry replaces Riemannian (U51) quadratic norms by a direction-dependent norm on tangent
// vectors. The RiemannianFinslerMetric witness derives its norm from a U51 metric, while the Randers
// metric adds a bounded linear term and so is genuinely non-quadratic. Conformal geometry keeps only the
// metric's conformal class: a positive scale factor preserves angles while changing lengths. Both
// contracts state only the norm or metric components they need.
/// <summary>A Finsler metric: a direction-dependent norm over a base point.</summary>
public interface IFinslerMetric
{
    /// <summary>The norm of a tangent direction at a base point.</summary>
    /// <param name="point">The base point coordinates.</param>
    /// <param name="direction">The tangent direction.</param>
    /// <returns>The Finsler length of the direction.</returns>
    double Norm(double[] point, double[] direction);
}

/// <summary>The Finsler norm induced by a U51 Riemannian metric.</summary>
/// <param name="metric">The underlying Riemannian metric.</param>
public readonly struct RiemannianFinslerMetric(IRiemannianMetric metric) : IFinslerMetric
{
    private readonly IRiemannianMetric _metric = metric ?? throw new ArgumentNullException(nameof(metric));

    /// <inheritdoc/>
    public double Norm(double[] point, double[] direction)
    {
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(direction);

        if (point.Length < _metric.Dimension || direction.Length < _metric.Dimension)
        {
            throw new ArgumentException("The point and direction must cover every metric coordinate.");
        }

        var squared = 0.0;

        for (var first = 0; first < _metric.Dimension; first++)
        {
            for (var second = 0; second < _metric.Dimension; second++)
            {
                squared += _metric.Component(first, second, point) * direction[first] * direction[second];
            }
        }

        return Math.Sqrt(Math.Max(0.0, squared));
    }
}

/// <summary>The Randers norm α(v)+β(v) with α Euclidean and β(v)=0.25 v_x, a non-quadratic Finsler norm.</summary>
public readonly struct RandersFinslerMetric : IFinslerMetric
{
    /// <inheritdoc/>
    public double Norm(double[] point, double[] direction)
    {
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(direction);

        if (direction.Length < 2)
        {
            throw new ArgumentException("The Randers plane needs two direction coordinates.", nameof(direction));
        }

        return Math.Sqrt((direction[0] * direction[0]) + (direction[1] * direction[1])) + (0.25 * direction[0]);
    }
}

/// <summary>Finsler norm laws: positivity, positive homogeneity and the triangle inequality.</summary>
public static class FinslerGeometry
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

                if (metric.Norm(point, sum) > leftNorm + rightNorm + Tolerance)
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

            if (norm < -Tolerance || direction.All(component => component == 0.0) && Math.Abs(norm) > Tolerance)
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

                if (Math.Abs(scaledNorm - (scale * norm)) > Tolerance)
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

/// <summary>A Riemannian metric scaled by a positive point-dependent conformal factor.</summary>
public sealed class ConformalScaledMetric : IRiemannianMetric
{
    private readonly IRiemannianMetric _inner;
    private readonly Func<double[], double> _factor;

    /// <summary>Wraps a metric with a positive scale factor.</summary>
    /// <param name="inner">The underlying Riemannian metric.</param>
    /// <param name="factor">The positive conformal factor at each point.</param>
    public ConformalScaledMetric(IRiemannianMetric inner, Func<double[], double> factor)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _factor = factor ?? throw new ArgumentNullException(nameof(factor));
    }

    /// <inheritdoc/>
    public IManifold UnderlyingManifold => _inner.UnderlyingManifold;

    /// <inheritdoc/>
    public int Dimension => _inner.Dimension;

    /// <inheritdoc/>
    public double Component(int first, int second, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);
        var scale = _factor(point);

        if (scale <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(point), "The conformal factor must be positive.");
        }

        return scale * _inner.Component(first, second, point);
    }

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);
        const double step = 1e-6;
        var plus = (double[])point.Clone();
        var minus = (double[])point.Clone();
        plus[direction] += step;
        minus[direction] -= step;
        var derivative = (_factor(plus) - _factor(minus)) / (2.0 * step);
        var scale = _factor(point);
        return (derivative * _inner.Component(first, second, point))
            + (scale * _inner.Derivative(first, second, direction, point));
    }
}

/// <summary>Angles and conformal-equivalence checks for U51 Riemannian metrics.</summary>
public static class ConformalGeometry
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
