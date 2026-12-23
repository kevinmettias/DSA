namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The round metric of a sphere of radius R in spherical coordinates (θ, φ).</summary>
/// <param name="radius">The positive sphere radius.</param>
public readonly struct RoundSphereMetric(double radius) : IRiemannianMetric
{
    private readonly double _radius = radius > 0 ? radius : throw new ArgumentOutOfRangeException(nameof(radius));

    /// <inheritdoc/>
    public IManifold UnderlyingManifold => new EuclideanManifold(2);

    /// <inheritdoc/>
    public int Dimension => 2;

    /// <inheritdoc/>
    public double Component(int first, int second, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (first == 0 && second == 0)
        {
            return _radius * _radius;
        }

        if (first == 1 && second == 1)
        {
            var sine = Math.Sin(point[0]);
            return _radius * _radius * sine * sine;
        }

        return 0.0;
    }

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (first == 1 && second == 1 && direction == 0)
        {
            return 2.0 * _radius * _radius * Math.Sin(point[0]) * Math.Cos(point[0]);
        }

        return 0.0;
    }
}
