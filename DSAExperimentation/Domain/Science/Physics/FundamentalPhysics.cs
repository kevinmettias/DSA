using DSAExperimentation.Domain.Mathematics.Differential;
using DSAExperimentation.Domain.Mathematics.Geometry;

namespace DSAExperimentation.Domain.Science.Physics;

/// <summary>The static 2+1-dimensional Lorentzian sphere spacetime metric -dt² + R²(dθ² + sin²θ dφ²).</summary>
/// <param name="radius">The positive sphere radius.</param>
public readonly struct StaticSphereSpacetimeMetric(double radius) : IRiemannianMetric
{
    private readonly double _radius = radius > 0 ? radius : throw new ArgumentOutOfRangeException(nameof(radius));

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
            return _radius * _radius;
        }

        if (first == 2 && second == 2)
        {
            var sine = Math.Sin(point[1]);
            return _radius * _radius * sine * sine;
        }

        return 0.0;
    }

    /// <inheritdoc/>
    public double Derivative(int first, int second, int direction, double[] point)
    {
        ArgumentNullException.ThrowIfNull(point);

        if (first == 2 && second == 2 && direction == 1)
        {
            return 2.0 * _radius * _radius * Math.Sin(point[1]) * Math.Cos(point[1]);
        }

        return 0.0;
    }
}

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

/// <summary>General-relativity facts: Lorentzian spacetime, free fall and the contracted Bianchi law.</summary>
public static class GeneralRelativity
{
    /// <summary>The spacetime signature statement.</summary>
    public static string Spacetime => "Spacetime is a Lorentzian pseudo-Riemannian manifold.";

    /// <summary>Free fall is the geodesic equation ∇_{γ'} γ' = 0.</summary>
    public static string FreeFall => "Free fall follows the geodesic equation ∇_{γ'} γ' = 0.";

    /// <summary>The Einstein equation relates the Einstein tensor to stress-energy.</summary>
    public static string EinsteinEquation => "G_μν = 8π G T_μν up to geometrized units.";

    /// <summary>Checks that the static sphere metric is vacuum-divergence-free in its Einstein tensor.</summary>
    /// <param name="radius">The sphere radius.</param>
    /// <param name="tolerance">The tolerance for ∇G.</param>
    /// <returns>True when the contracted Bianchi divergence vanishes.</returns>
    public static bool EinsteinTensorDivergenceVanishes(double radius, double tolerance = 1e-3) =>
        RiemannianGeometry.IsEinsteinDivergenceFree(
            new StaticSphereSpacetimeMetric(radius),
            [0.0, 1.0, 0.0],
            tolerance);

    /// <summary>Checks free fall in flat spacetime.</summary>
    /// <returns>True when the Minkowski straight line is a geodesic.</returns>
    public static bool FlatFreeFallIsStraight() =>
        RiemannianGeometry.IsGeodesic(new MinkowskiMetric(), [0.0, 0.0, 0.0], [1.0, 0.0, 0.0], [0.0, 0.0, 0.0]);
}

/// <summary>A U(1) gauge connection A = (A_0, A_1) on the plane.</summary>
/// <param name="component0">The A_0 component function.</param>
/// <param name="component1">The A_1 component function.</param>
public sealed class U1Connection(Func<double, double, double> component0, Func<double, double, double> component1)
{
    /// <summary>The connection component in a coordinate direction.</summary>
    /// <param name="direction">The coordinate direction.</param>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>The potential component.</returns>
    public double Component(int direction, double x, double y) =>
        direction == 0 ? component0(x, y) : component1(x, y);

    /// <summary>Shifts the connection by a pure gradient dχ, leaving curvature invariant.</summary>
    /// <param name="gradient0">The ∂_0 χ function.</param>
    /// <param name="gradient1">The ∂_1 χ function.</param>
    /// <returns>The gauge-shifted connection.</returns>
    public U1Connection GaugeShift(
        Func<double, double, double> gradient0,
        Func<double, double, double> gradient1) =>
        new(
            (x, y) => component0(x, y) + gradient0(x, y),
            (x, y) => component1(x, y) + gradient1(x, y));
}

/// <summary>Electromagnetism as U(1) curvature of a connection and gauge invariance.</summary>
public static class Electromagnetism
{
    private const double Step = 1e-5;

    /// <summary>The field tensor F_01 = ∂_0 A_1 - ∂_1 A_0 at a point.</summary>
    /// <param name="connection">The U(1) connection.</param>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>The magnetic field component F_01.</returns>
    public static double FieldTensor(U1Connection connection, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(connection);
        var derivative0A1 = (connection.Component(1, x + Step, y) - connection.Component(1, x - Step, y)) / (2.0 * Step);
        var derivative1A0 = (connection.Component(0, x, y + Step) - connection.Component(0, x, y - Step)) / (2.0 * Step);
        return derivative0A1 - derivative1A0;
    }

    /// <summary>The uniform magnetic connection A = (-By/2, Bx/2).</summary>
    /// <param name="fieldStrength">The magnetic field B.</param>
    /// <returns>The connection.</returns>
    public static U1Connection UniformMagnetic(double fieldStrength) =>
        new((x, y) => -0.5 * fieldStrength * y, (x, y) => 0.5 * fieldStrength * x);

    /// <summary>Gauge invariance statement: F is unchanged by A ↦ A + dχ.</summary>
    public static string GaugeInvariance => "The field tensor F = dA is invariant under A ↦ A + dχ.";
}

/// <summary>A character row for one S_3 irreducible representation.</summary>
/// <param name="Name">The representation name.</param>
/// <param name="Dimension">Its dimension.</param>
/// <param name="Values">Character values on the three conjugacy classes.</param>
public sealed record S3Irrep(string Name, int Dimension, IReadOnlyList<int> Values);

/// <summary>The character table of the small gauge-group witness S_3 and standard-model facts.</summary>
public static class StandardModel
{
    /// <summary>The gauge group statement.</summary>
    public static string GaugeGroup => "SU(3) × SU(2) × U(1)";

    /// <summary>The spin-half particle statement.</summary>
    public static string SpinHalf => "A spin-½ particle carries the two-dimensional irreducible representation of SU(2).";

    /// <summary>The symmetry-breaking pattern statement.</summary>
    public static string HiggsBreaking => "The Higgs field breaks SU(2) × U(1) to U(1).";

    /// <summary>Conjugacy-class sizes of S_3: identity, transpositions and 3-cycles.</summary>
    public static IReadOnlyList<int> ClassSizes => [1, 3, 2];

    /// <summary>The three irreducible characters of S_3.</summary>
    public static IReadOnlyList<S3Irrep> Irreps { get; } =
    [
        new("trivial", 1, [1, 1, 1]),
        new("sign", 1, [1, -1, 1]),
        new("standard", 2, [2, 0, -1]),
    ];

    /// <summary>Checks character orthogonality Σ_classes |C| χ_i(C) χ_j(C) = |G| δ_ij.</summary>
    /// <returns>True when the character rows are orthonormal.</returns>
    public static bool CharactersAreOrthonormal()
    {
        for (var first = 0; first < Irreps.Count; first++)
        {
            for (var second = 0; second < Irreps.Count; second++)
            {
                var sum = 0;

                for (var index = 0; index < ClassSizes.Count; index++)
                {
                    sum += ClassSizes[index] * Irreps[first].Values[index] * Irreps[second].Values[index];
                }

                var expected = first == second ? 6 : 0;

                if (sum != expected)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
