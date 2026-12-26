using DSAExperimentation.Domain.Science.Physics.GaugeFields;
using DSAExperimentation.Transformations.LinearMaps.Unitary;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.ComplexNumbers;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Domain.Science.Physics.GaugeFields;

public sealed class YangMillsTests
{
    private const double Px = 0.3;
    private const double Py = 0.8;

    private static readonly ComplexMatrix2 X = new(Complex.Zero, new(0, 1), new(0, 1), Complex.Zero);
    private static readonly ComplexMatrix2 Y = new(Complex.Zero, Complex.One, new(-1, 0), Complex.Zero);
    private static readonly ComplexMatrix2 Z = new(new(0, 1), Complex.Zero, Complex.Zero, new(0, -1));

    // With iσ for the generators, [iσx, iσy] = −2iσz. Constant potentials 3iσx and 5iσy have no derivatives.
    [Fact]
    public void ConstantPotentials_HaveCurvatureFromTheirCommutator()
    {
        var (three, five, none) = (SmoothFormula.Constant(3), SmoothFormula.Constant(5), SmoothFormula.Constant(0));

        AssertClose(Z * -30, YangMills.Curvature(X * 3, Y * 5, ComplexMatrix2.Zero, ComplexMatrix2.Zero));
        AssertClose(Z * -30, YangMills.Curvature([(X, new(three, none)), (Y, new(none, five))], Px, Py));
    }

    // Along one generator the commutator is gone and what is left is the electromagnetic field ∂₀A₁ − ∂₁A₀. For
    // A₀ = xy² and A₁ = x³y that is 3x²y − 2xy.
    [Fact]
    public void AbelianPotential_HasTheElectromagneticField()
    {
        var (x, y) = (SmoothFormula.Variable(0).Expression, SmoothFormula.Variable(1).Expression);
        var potential = new U1Connection(new SmoothFormula(x * y * y), new SmoothFormula(x * x * x * y));

        AssertClose(Z * ((3 * 0.25 * 2) - (2 * 0.5 * 2)), YangMills.Curvature([(Z, potential)], 0.5, 2.0));
    }

    // The potential g⁻¹dg of g = exp(xX)·exp(y²Y) is only a change of frame, so its curvature vanishes, although neither
    // the commutator nor the derivatives do.
    [Fact]
    public void PureGauge_IsFlat()
    {
        var (a0, a1) = Matrices(new ChangedFrame(IsPure: true));

        AssertClose(Inverse(Py) * X * Rotation(Y, Py * Py), a0);
        AssertClose(Y * (2 * Py), a1);
        AssertClose(ComplexMatrix2.Zero, YangMills.Curvature(Potential(new ChangedFrame(IsPure: true)), Px, Py));
        Assert.True(Size((a0 * a1) - (a1 * a0)) > 1);
    }

    // Changing the frame of any potential by a g that varies from point to point, A' = g⁻¹Ag + g⁻¹dg, only turns the
    // curvature: F' = g⁻¹Fg. The derivatives of g cancel against the commutator, so a different commutator term fails.
    [Fact]
    public void GaugeChange_ConjugatesTheCurvature()
    {
        var frame = Rotation(X, Px) * Rotation(Y, Py * Py);
        var inverse = Rotation(Y, -Py * Py) * Rotation(X, -Px);
        var (a0, a1) = Matrices(default(Given));
        var (changed0, changed1) = Matrices(new ChangedFrame(IsPure: false));

        AssertClose((inverse * a0 * frame) + (Inverse(Py) * X * Rotation(Y, Py * Py)), changed0);
        AssertClose((inverse * a1 * frame) + (Y * (2 * Py)), changed1);

        var curvature = YangMills.Curvature(Potential(default(Given)), Px, Py);
        Assert.True(Size(curvature) > 1);
        AssertClose(inverse * curvature * frame, YangMills.Curvature(Potential(new ChangedFrame(IsPure: false)), Px, Py));
    }

    private static ComplexMatrix2 Inverse(double y) => Rotation(Y, -y * y);

    // exp(angle·G) = cos(angle) + sin(angle)·G, because each generator squares to −1.
    private static ComplexMatrix2 Rotation(ComplexMatrix2 generator, double angle) =>
        (ComplexMatrix2.Identity * Math.Cos(angle)) + (generator * Math.Sin(angle));

    private static (ComplexMatrix2 Along0, ComplexMatrix2 Along1) Matrices<TField>(TField field)
        where TField : struct, IField
    {
        var along = new double[2][];

        for (var direction = 0; direction < 2; direction++)
        {
            along[direction] = [.. Enumerable.Range(0, 3).Select(generator => new Share<TField>(field, direction, generator).ValueAt(Px, Py))];
        }

        return ((X * along[0][0]) + (Y * along[0][1]) + (Z * along[0][2]), (X * along[1][0]) + (Y * along[1][1]) + (Z * along[1][2]));
    }

    private static (ComplexMatrix2 Generator, U1Connection Potential)[] Potential<TField>(TField field)
        where TField : struct, IField =>
    [
        .. new[] { X, Y, Z }.Select((matrix, generator) =>
            (matrix, new U1Connection(new Share<TField>(field, 0, generator), new Share<TField>(field, 1, generator)))),
    ];

    private static double Size(ComplexMatrix2 matrix) =>
        matrix.A.Magnitude + matrix.B.Magnitude + matrix.C.Magnitude + matrix.D.Magnitude;

    private static void AssertClose(ComplexMatrix2 expected, ComplexMatrix2 actual) => Assert.Equal(0, Size(expected - actual), 1e-13);

    // A potential along both directions at once, as its shares of X, Y and Z.
    private interface IField
    {
        (TNumber X, TNumber Y, TNumber Z) Along<TNumber>(int direction, ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber>;
    }

    private sealed class Share<TField>(TField field, int direction, int generator) : ISmoothFunction
        where TField : struct, IField
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber>
        {
            var shares = field.Along(direction, point);

            return generator == 0 ? shares.X : generator == 1 ? shares.Y : shares.Z;
        }
    }

    // A₀ = yX + xyZ and A₁ = xY + y²X.
    private readonly struct Given : IField
    {
        public (TNumber X, TNumber Y, TNumber Z) Along<TNumber>(int direction, ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> =>
            direction == 0 ? (point[1], 0.0, point[0] * point[1]) : (point[1] * point[1], point[0], 0.0);
    }

    // g⁻¹Ag + g⁻¹dg for g = exp(xX)·exp(y²Y). Going between exp(−aX) and exp(aX) turns Y and Z by the angle 2a, because
    // [Y, X] = 2Z and [Z, X] = −2Y, and between those of Y it turns Z and X in the same way.
    private readonly record struct ChangedFrame(bool IsPure) : IField
    {
        public (TNumber X, TNumber Y, TNumber Z) Along<TNumber>(int direction, ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber>
        {
            var (x, y, z) = IsPure ? (TNumber.Zero, TNumber.Zero, TNumber.Zero) : default(Given).Along(direction, point);
            (y, z) = Turned(y, z, 2.0 * point[0]);
            x = direction == 0 ? x + 1.0 : x;
            (z, x) = Turned(z, x, 2.0 * point[1] * point[1]);
            y = direction == 1 ? y + (2.0 * point[1]) : y;

            return (x, y, z);
        }

        private static (TNumber First, TNumber Second) Turned<TNumber>(TNumber first, TNumber second, TNumber angle)
            where TNumber : struct, ISmoothNumber<TNumber>
        {
            var (cosine, sine) = (TNumber.Cos(angle), TNumber.Sin(angle));

            return ((cosine * first) - (sine * second), (sine * first) + (cosine * second));
        }
    }
}
