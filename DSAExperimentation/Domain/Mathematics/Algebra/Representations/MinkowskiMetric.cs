using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The flat three-dimensional Minkowski metric diag(-1, 1, 1).</summary>
public readonly struct MinkowskiMetric : IRiemannianMetric
{
    /// <inheritdoc/>
    public IManifold UnderlyingManifold => new EuclideanManifold(3);

    /// <inheritdoc/>
    public int Dimension => 3;

    /// <inheritdoc/>
    public double Component(int first, int second, double[] point) =>
        first != second ? 0.0 : first == 0 ? -1.0 : 1.0;

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point) => 0.0;
}
