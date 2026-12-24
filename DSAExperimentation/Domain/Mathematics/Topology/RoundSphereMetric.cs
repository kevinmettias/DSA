namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The round metric of a sphere of radius R in spherical coordinates (θ, φ).</summary>
/// <param name="radius">The positive sphere radius.</param>
public readonly struct RoundSphereMetric(double radius) : IRiemannianMetric
{
    private readonly double _radius = radius > 0 ? radius : throw new ArgumentOutOfRangeException(nameof(radius));

    // No radius stands out but one, so the default value of the type is the sphere of radius one, on which the distances
    // are the angles themselves, and not a sphere of radius 0 on which every distance is 0.
    private double Radius => _radius == 0 ? 1 : _radius;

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
            return Radius * Radius;
        }

        if (first == 1 && second == 1)
        {
            var sine = Math.Sin(point[0]);
            return Radius * Radius * sine * sine;
        }

        return 0.0;
    }

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (first == 1 && second == 1 && direction == 0)
        {
            return 2.0 * Radius * Radius * Math.Sin(point[0]) * Math.Cos(point[0]);
        }

        return 0.0;
    }
}
