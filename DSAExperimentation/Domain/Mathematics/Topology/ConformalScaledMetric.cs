namespace DSAExperimentation.Domain.Mathematics.Topology;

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
