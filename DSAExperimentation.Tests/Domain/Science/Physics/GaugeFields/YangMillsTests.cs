using DSAExperimentation.Domain.Science.Physics.GaugeFields;
using DSAExperimentation.Transformations.LinearMaps.Unitary;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Tests.Domain.Science.Physics.GaugeFields;

public sealed class YangMillsTests
{
    private static readonly ComplexMatrix2 X = new(Complex.Zero, new(0, 1), new(0, 1), Complex.Zero);
    private static readonly ComplexMatrix2 Y = new(Complex.Zero, Complex.One, new(-1, 0), Complex.Zero);
    private static readonly ComplexMatrix2 Z = new(new(0, 1), Complex.Zero, Complex.Zero, new(0, -1));

    // With iσ for the generators, [iσx, iσy] = −2iσz. Constant potentials 3iσx and 5iσy have no derivatives.
    [Fact]
    public void ConstantPotentials_HaveCurvatureFromTheirCommutator() =>
        AssertClose(
            Times(Z, -30),
            YangMills.Curvature(Times(X, 3), Times(Y, 5), ComplexMatrix2.Zero, ComplexMatrix2.Zero));

    // Along one generator the commutator is gone and what is left is the electromagnetic field ∂₀A₁ − ∂₁A₀. For
    // A₀ = xy² and A₁ = x³y that is 3x²y − 2xy.
    [Fact]
    public void AbelianPotential_HasTheElectromagneticField() =>
        AssertClose(
            Times(Z, (3 * 0.25 * 2) - (2 * 0.5 * 2)),
            YangMills.Curvature((x, y) => Times(Z, x * y * y), (x, y) => Times(Z, x * x * x * y), 0.5, 2.0));

    // The potential g⁻¹dg of g = exp(ixσx)·exp(iy²σy) is only a change of frame, so its curvature vanishes, although
    // neither the commutator nor the derivatives do.
    [Fact]
    public void PureGauge_IsFlat()
    {
        const double Px = 0.3;
        const double Py = 0.8;

        AssertClose(ComplexMatrix2.Zero, YangMills.Curvature(Frame0, Frame1, Px, Py));
        Assert.True(Size((Frame0(Px, Py) * Frame1(Px, Py)) + Times(Frame1(Px, Py) * Frame0(Px, Py), -1)) > 1);
    }

    // Changing the frame of any potential by a g that varies from point to point, A' = g⁻¹Ag + g⁻¹dg, only turns the
    // curvature: F' = g⁻¹Fg. The derivatives of g cancel against the commutator, so a different commutator term fails.
    [Fact]
    public void GaugeChange_ConjugatesTheCurvature()
    {
        const double Px = 0.2;
        const double Py = 0.6;

        AssertClose(
            Inverse(Px, Py) * YangMills.Curvature(A0, A1, Px, Py) * Frame(Px, Py),
            YangMills.Curvature(
                (x, y) => (Inverse(x, y) * A0(x, y) * Frame(x, y)) + Frame0(x, y),
                (x, y) => (Inverse(x, y) * A1(x, y) * Frame(x, y)) + Frame1(x, y),
                Px,
                Py));

        static ComplexMatrix2 A0(double x, double y) => Times(X, y) + Times(Z, x * y);

        static ComplexMatrix2 A1(double x, double y) => Times(Y, x) + Times(X, y * y);
    }

    // The frame g = exp(ixσx)·exp(iy²σy), its inverse, and the two parts of g⁻¹dg.
    private static ComplexMatrix2 Frame(double x, double y) => Rotation(X, x) * Rotation(Y, y * y);

    private static ComplexMatrix2 Inverse(double x, double y) => Rotation(Y, -y * y) * Rotation(X, -x);

    private static ComplexMatrix2 Frame0(double x, double y) => Rotation(Y, -y * y) * X * Rotation(Y, y * y);

    private static ComplexMatrix2 Frame1(double x, double y) => Times(Y, 2 * y);

    // exp(angle·G) = cos(angle) + sin(angle)·G, because each generator squares to −1.
    private static ComplexMatrix2 Rotation(ComplexMatrix2 generator, double angle) =>
        Times(ComplexMatrix2.Identity, Math.Cos(angle)) + Times(generator, Math.Sin(angle));

    private static ComplexMatrix2 Times(ComplexMatrix2 matrix, double scalar) =>
        new(matrix.A * scalar, matrix.B * scalar, matrix.C * scalar, matrix.D * scalar);

    private static double Size(ComplexMatrix2 matrix) =>
        matrix.A.Magnitude + matrix.B.Magnitude + matrix.C.Magnitude + matrix.D.Magnitude;

    private static void AssertClose(ComplexMatrix2 expected, ComplexMatrix2 actual) =>
        Assert.InRange(Size(expected + Times(actual, -1)), 0, 1e-4);
}
