namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The flat Euclidean metric in two dimensions.</summary>
public readonly struct EuclideanRiemannianMetric : IRiemannianMetric
{
    /// <inheritdoc/>
    public IManifold UnderlyingManifold => new EuclideanManifold(2);

    /// <inheritdoc/>
    public int Dimension => 2;

    /// <inheritdoc/>
    public double Component(int first, int second, double[] point) => first == second ? 1.0 : 0.0;

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point) => 0.0;
}
