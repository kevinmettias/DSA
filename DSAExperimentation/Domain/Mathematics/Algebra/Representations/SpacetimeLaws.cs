using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>General-relativity facts: Lorentzian spacetime, free fall and the contracted Bianchi law.</summary>
public static class SpacetimeLaws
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
        RiemannianCurvature.IsEinsteinDivergenceFree(
            new StaticSphereSpacetimeMetric(radius),
            [0.0, 1.0, 0.0],
            tolerance);

    /// <summary>Checks free fall in flat spacetime.</summary>
    /// <returns>True when the Minkowski straight line is a geodesic.</returns>
    public static bool FlatFreeFallIsStraight() =>
        RiemannianCurvature.IsGeodesic(new MinkowskiMetric(), [0.0, 0.0, 0.0], [1.0, 0.0, 0.0], [0.0, 0.0, 0.0]);
}
