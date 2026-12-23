namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
