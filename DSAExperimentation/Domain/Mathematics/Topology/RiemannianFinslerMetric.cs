namespace DSAExperimentation.Domain.Mathematics.Topology;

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
