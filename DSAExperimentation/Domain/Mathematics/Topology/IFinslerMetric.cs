namespace DSAExperimentation.Domain.Mathematics.Topology;

// Finsler geometry replaces Riemannian (U51) quadratic norms by a direction-dependent norm on tangent
// vectors. The RiemannianFinslerMetric witness derives its norm from a U51 metric, while the Randers
// metric adds a bounded linear term and so is genuinely non-quadratic. Conformal geometry keeps only the
// metric's conformal class: a positive scale factor preserves angles while changing lengths. Both
// contracts state only the norm or metric components they need.
/// <summary>A Finsler metric: a direction-dependent norm over a base point.</summary>
public interface IFinslerMetric
{
    /// <summary>The norm of a tangent direction at a base point.</summary>
    /// <param name="point">The base point coordinates.</param>
    /// <param name="direction">The tangent direction.</param>
    /// <returns>The Finsler length of the direction.</returns>
    double Norm(double[] point, double[] direction);
}
