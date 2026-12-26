namespace DSAExperimentation.Relations.Spaces.Manifolds;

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

        return Math.Sqrt(Math.Max(0.0, _metric.Inner(point, direction, direction)));
    }
}
