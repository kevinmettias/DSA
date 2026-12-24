using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The static 2+1-dimensional Lorentzian sphere spacetime metric -dt² + R²(dθ² + sin²θ dφ²).</summary>
/// <param name="radius">The positive sphere radius.</param>
public readonly struct StaticSphereSpacetimeMetric(double radius) : IRiemannianMetric
{
    private readonly double _radius = radius > 0 ? radius : throw new ArgumentOutOfRangeException(nameof(radius));

    // As for the sphere itself, the default value of the type is the one of radius one, not a spacetime whose space part
    // has vanished.
    private double Radius => _radius == 0 ? 1 : _radius;

    /// <inheritdoc/>
    public IManifold UnderlyingManifold => new EuclideanManifold(3);

    /// <inheritdoc/>
    public int Dimension => 3;

    /// <inheritdoc/>
    public double Component(int first, int second, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (first == 0 && second == 0)
        {
            return -1.0;
        }

        if (first == 1 && second == 1)
        {
            return Radius * Radius;
        }

        if (first == 2 && second == 2)
        {
            var sine = Math.Sin(point[1]);
            return Radius * Radius * sine * sine;
        }

        return 0.0;
    }

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (first == 2 && second == 2 && direction == 1)
        {
            return 2.0 * Radius * Radius * Math.Sin(point[1]) * Math.Cos(point[1]);
        }

        return 0.0;
    }
}
