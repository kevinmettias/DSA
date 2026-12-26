using System.Runtime.InteropServices;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

/// <summary>Christoffel symbols, curvature tensors and geodesic checks for a metric.</summary>
public static class RiemannianCurvature
{
    private const double Tolerance = 1e-9;

    /// <summary>Computes the Levi-Civita Christoffel symbols Γ^k_ij at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>A [dimension, dimension, dimension] array indexed [k, i, j].</returns>
    public static double[,,] Christoffel(IRiemannianMetric metric, double[] point)
    {
        var geometry = At(metric, point);
        var size = metric.Dimension;

        return Filled(new double[size, size, size], geometry.Christoffel);
    }

    /// <summary>Checks that a connection is torsion-free: Γ^k_ij = Γ^k_ji.</summary>
    /// <param name="connection">The connection's symbols, indexed [k, i, j].</param>
    /// <returns>True when the symmetry holds.</returns>
    public static bool IsTorsionFree(double[,,] connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        for (var upper = 0; upper < connection.GetLength(0); upper++)
        {
            for (var first = 0; first < connection.GetLength(1); first++)
            {
                for (var second = 0; second < first; second++)
                {
                    var (one, other) = (connection[upper, first, second], connection[upper, second, first]);

                    if (!(Math.Abs(one - other) <= Tolerance * (Math.Abs(one) + Math.Abs(other))))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    // Many connections keep the metric and many are without torsion. The one of Levi and Civita is the only one that does
    // both, so these two checks together say which connection Christoffel has to give.
    /// <summary>Checks that a connection keeps a metric at a point: ∂_k g_ij = Γ^m_ki g_mj + Γ^m_kj g_im.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="connection">The connection's symbols at the point, indexed [k, i, j].</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>True when the inner product of two directions carried along stays the same.</returns>
    public static bool IsMetricCompatible(IRiemannianMetric metric, double[,,] connection, double[] point)
    {
        ArgumentNullException.ThrowIfNull(connection);
        var geometry = At(metric, point);
        var changes = geometry.MetricChanges();
        var size = metric.Dimension;

        for (var direction = 0; direction < size; direction++)
        {
            for (var first = 0; first < size; first++)
            {
                for (var second = 0; second < size; second++)
                {
                    var covariant = changes[direction][(first * size) + second].Value;
                    var terms = Math.Abs(covariant);

                    for (var middle = 0; middle < size; middle++)
                    {
                        var turned = connection[middle, direction, first] * geometry.Components[(middle * size) + second];
                        var other = connection[middle, direction, second] * geometry.Components[(first * size) + middle];
                        covariant -= turned + other;
                        terms += Math.Abs(turned) + Math.Abs(other);
                    }

                    if (!(Math.Abs(covariant) <= Tolerance * terms))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Computes the lower Riemann curvature tensor R_ρσμν at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>A rank-four array indexed [rho, sigma, mu, nu].</returns>
    public static double[,,,] RiemannTensor(IRiemannianMetric metric, double[] point)
    {
        var geometry = At(metric, point);
        var size = metric.Dimension;

        return Filled(new double[size, size, size, size], geometry.Riemann);
    }

    /// <summary>The Ricci tensor Ric_ij = g^{kl} R_li k j.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The Ricci tensor matrix.</returns>
    public static double[,] RicciTensor(IRiemannianMetric metric, double[] point)
    {
        var geometry = At(metric, point);

        return Filled(new double[metric.Dimension, metric.Dimension], geometry.Ricci);
    }

    /// <summary>The scalar curvature g^{ij} Ric_ij.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The scalar curvature.</returns>
    public static double ScalarCurvature(IRiemannianMetric metric, double[] point) => At(metric, point).Scalar;

    /// <summary>The Einstein tensor G_ij = Ric_ij - 1/2 S g_ij.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The Einstein tensor matrix.</returns>
    public static double[,] EinsteinTensor(IRiemannianMetric metric, double[] point)
    {
        var geometry = At(metric, point);

        return Filled(new double[metric.Dimension, metric.Dimension], geometry.Einstein);
    }

    /// <summary>The Weyl conformal tensor W_ijkl.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The rank-four tensor; identically zero in fewer than three dimensions.</returns>
    public static double[,,,] WeylTensor(IRiemannianMetric metric, double[] point)
    {
        var geometry = At(metric, point);
        var size = metric.Dimension;

        return Filled(new double[size, size, size, size], geometry.Weyl);
    }

    /// <summary>The covariant divergence ∇_i G^{i j} of the Einstein tensor at a point.</summary>
    /// <param name="metric">The Riemannian (or pseudo-Riemannian) metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The divergence vector, one component per coordinate.</returns>
    public static double[] EinsteinDivergence(IRiemannianMetric metric, double[] point) =>
        [.. At(metric, point).EinsteinDivergence.Select(component => component.Value)];

    /// <summary>Checks the Bianchi law ∇_i G^{i j} = 0 at a point.</summary>
    /// <param name="metric">The metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <param name="tolerance">
    /// The tolerance per divergence component, absolute while the curvature is at most 1 and in proportion above that.
    /// </param>
    /// <returns>True when every component vanishes within tolerance.</returns>
    public static bool IsEinsteinDivergenceFree(IRiemannianMetric metric, double[] point, double tolerance = Tolerance)
    {
        var geometry = At(metric, point);
        var size = metric.Dimension;
        var divergence = geometry.EinsteinDivergence;

        // With one index up and one down the tensor is a curvature, one over the square of a length. A divergence is that
        // over one more length, and a component along a coordinate has the unit of that coordinate on top.
        var curvature = geometry.MixedEinstein.Max(entry => Math.Abs(entry.Value));

        return Enumerable.Range(0, size).All(component => Math.Abs(divergence[component])
            <= tolerance * (1.0 + (Math.Pow(curvature, 1.5) * Math.Sqrt(Math.Abs(geometry.Inverse[component * (size + 1)])))));
    }

    // Every term grows with the square of the speed, and so does the accepted error: how fast the parameter runs along the
    // curve does not matter.
    /// <summary>Checks the geodesic equation γ'' + Γ(γ', γ') = 0 at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <param name="velocity">The coordinate velocity.</param>
    /// <param name="acceleration">The coordinate acceleration.</param>
    /// <param name="tolerance">The accepted error as a share of the terms and of the squared speed.</param>
    /// <returns>True when the residual vanishes.</returns>
    public static bool IsGeodesic(
        IRiemannianMetric metric,
        double[] point,
        double[] velocity,
        double[] acceleration,
        double tolerance = Tolerance)
    {
        ArgumentNullException.ThrowIfNull(velocity);
        ArgumentNullException.ThrowIfNull(acceleration);
        var gamma = Christoffel(metric, point);
        var dimension = metric.Dimension;
        var squaredSpeed = velocity.Sum(component => component * component);

        for (var upper = 0; upper < dimension; upper++)
        {
            var residual = acceleration[upper];
            var size = Math.Abs(acceleration[upper]);

            for (var first = 0; first < dimension; first++)
            {
                for (var second = 0; second < dimension; second++)
                {
                    var term = gamma[upper, first, second] * velocity[first] * velocity[second];
                    residual += term;
                    size += Math.Abs(term);
                }
            }

            if (!(Math.Abs(residual) <= tolerance * (size + squaredSpeed)))
            {
                return false;
            }
        }

        return true;
    }

    private static MetricAtPoint<RealNumber> At(IRiemannianMetric metric, double[] point)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);

        if (point.Length < metric.Dimension)
        {
            throw new ArgumentException($"The point must have all {metric.Dimension} coordinates.", nameof(point));
        }

        return new(metric, MemoryMarshal.Cast<double, RealNumber>(point).ToArray());
    }

    // An array of any rank holds its entries in the same order as one row after another.
    private static TArray Filled<TArray>(TArray target, RealNumber[] entries)
        where TArray : class
    {
        Buffer.BlockCopy(Array.ConvertAll(entries, entry => entry.Value), 0, (Array)(object)target, 0, entries.Length * sizeof(double));

        return target;
    }
}
