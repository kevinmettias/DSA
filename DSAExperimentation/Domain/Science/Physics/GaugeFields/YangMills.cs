using DSAExperimentation.Transformations.LinearMaps.Unitary;
using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Domain.Science.Physics.GaugeFields;

// The potential is a pair of matrices A0, A1 in the Lie algebra of the gauge group. Its curvature has a term that the
// electromagnetic field lacks: the commutator, by which the field acts as its own source.
//
// Along each generator of the algebra stands a potential like that of electromagnetism, and each of those has its own
// field. Only the commutator brings two of them together. With a single generator it is electromagnetism.
/// <summary>The curvature F = dA + A∧A of a matrix-valued gauge potential on the plane.</summary>
public static class YangMills
{
    /// <summary>Computes ∂₀A₁ − ∂₁A₀ + [A₀, A₁] at a point.</summary>
    /// <param name="a0">The potential along the first coordinate.</param>
    /// <param name="a1">The potential along the second coordinate.</param>
    /// <param name="derivative0OfA1">The derivative of A₁ along the first coordinate.</param>
    /// <param name="derivative1OfA0">The derivative of A₀ along the second coordinate.</param>
    /// <returns>The curvature component F₀₁.</returns>
    public static ComplexMatrix2 Curvature(
        ComplexMatrix2 a0, ComplexMatrix2 a1, ComplexMatrix2 derivative0OfA1, ComplexMatrix2 derivative1OfA0) =>
        derivative0OfA1 - derivative1OfA0 + Commutator(a0, a1);

    /// <summary>Computes the curvature of a potential given as a function of the point.</summary>
    /// <param name="potential">The generators of the algebra, each with the potential that stands along it.</param>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>The curvature component F₀₁.</returns>
    public static ComplexMatrix2 Curvature(
        IReadOnlyList<(ComplexMatrix2 Generator, U1Connection Potential)> potential, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(potential);
        ComplexMatrix2 Total(Func<U1Connection, double> share) =>
            potential.Aggregate(ComplexMatrix2.Zero, (sum, part) => sum + (part.Generator * share(part.Potential)));

        return Total(part => U1FieldStrength.FieldTensor(part, x, y)) + Commutator(
            Total(part => part.Component(0).ValueAt(x, y)), Total(part => part.Component(1).ValueAt(x, y)));
    }

    private static ComplexMatrix2 Commutator(ComplexMatrix2 left, ComplexMatrix2 right) => (left * right) - (right * left);
}
