namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A Riemannian metric on a manifold with first coordinate derivatives of its components.</summary>
public interface IRiemannianMetric
{
    /// <summary>The underlying manifold.</summary>
    IManifold UnderlyingManifold { get; }

    /// <summary>The manifold dimension.</summary>
    int Dimension { get; }

    /// <summary>The metric component g_ij at a coordinate point.</summary>
    /// <param name="first">The first tensor index.</param>
    /// <param name="second">The second tensor index.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The metric component.</returns>
    double Component(int first, int second, double[] point);

    /// <summary>The derivative ∂_direction g_ij at a coordinate point.</summary>
    /// <param name="first">The first tensor index.</param>
    /// <param name="second">The second tensor index.</param>
    /// <param name="direction">The coordinate direction.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The partial derivative.</returns>
    double Derivative(int first, int second, int direction, double[] point);
}
