using DSAExperimentation.Transformations.LinearMaps.Unitary;

namespace DSAExperimentation.Domain.Science.Physics.GaugeFields;

// The potential is a pair of matrices A0, A1 in the Lie algebra of the gauge group. Its curvature has a term that the
// electromagnetic field lacks: the commutator, by which the field acts as its own source.
/// <summary>The curvature F = dA + A∧A of a matrix-valued gauge potential on the plane.</summary>
public static class YangMills
{
    private const double DifferenceStep = 1e-3;

    /// <summary>Computes ∂₀A₁ − ∂₁A₀ + [A₀, A₁] at a point.</summary>
    /// <param name="a0">The potential along the first coordinate.</param>
    /// <param name="a1">The potential along the second coordinate.</param>
    /// <param name="derivative0OfA1">The derivative of A₁ along the first coordinate.</param>
    /// <param name="derivative1OfA0">The derivative of A₀ along the second coordinate.</param>
    /// <returns>The curvature component F₀₁.</returns>
    public static ComplexMatrix2 Curvature(
        ComplexMatrix2 a0, ComplexMatrix2 a1, ComplexMatrix2 derivative0OfA1, ComplexMatrix2 derivative1OfA0) =>
        Subtract(derivative0OfA1, derivative1OfA0) + Subtract(a0 * a1, a1 * a0);

    /// <summary>Computes the curvature of a potential given as a function of the point.</summary>
    /// <param name="a0">The potential along the first coordinate.</param>
    /// <param name="a1">The potential along the second coordinate.</param>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>The curvature component F₀₁, with derivatives by central differences.</returns>
    public static ComplexMatrix2 Curvature(
        Func<double, double, ComplexMatrix2> a0, Func<double, double, ComplexMatrix2> a1, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(a0);
        ArgumentNullException.ThrowIfNull(a1);
        return Curvature(
            a0(x, y),
            a1(x, y),
            Slope(a1(x - DifferenceStep, y), a1(x + DifferenceStep, y)),
            Slope(a0(x, y - DifferenceStep), a0(x, y + DifferenceStep)));
    }

    private static ComplexMatrix2 Slope(ComplexMatrix2 before, ComplexMatrix2 after)
    {
        var change = Subtract(after, before);
        const double Scale = 1.0 / (2.0 * DifferenceStep);
        return new(change.A * Scale, change.B * Scale, change.C * Scale, change.D * Scale);
    }

    private static ComplexMatrix2 Subtract(ComplexMatrix2 left, ComplexMatrix2 right) =>
        new(left.A - right.A, left.B - right.B, left.C - right.C, left.D - right.D);
}
