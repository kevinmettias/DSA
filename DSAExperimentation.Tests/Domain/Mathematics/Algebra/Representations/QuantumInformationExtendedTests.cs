using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class QuantumInformationExtendedTests
{
    private static readonly Complex[][] ProjectZero =
    [
        [Complex.One, Complex.Zero],
        [Complex.Zero, Complex.Zero],
    ];

    private static readonly Complex[][] PureOne =
    [
        [Complex.Zero, Complex.Zero],
        [Complex.Zero, Complex.One],
    ];

    [Fact]
    public void PartialTraceOfBellState_IsMaximallyMixedAndPureEntropyIsOne()
    {
        var root = 1.0 / Math.Sqrt(2);
        Complex[] bell = [new(root, 0), Complex.Zero, Complex.Zero, new(root, 0)];
        var density = DensityMatrix.FromPure(bell);
        var reduced = DensityMatrix.PartialTraceSecondQubit(density);

        Assert.Equal(0.5, reduced[0][0].Real, 12);
        Assert.Equal(0.5, reduced[1][1].Real, 12);
        Assert.Equal(0, reduced[0][1].Magnitude, 12);
        Assert.Equal(1, QuantumInformation.VonNeumannEntropy(reduced), 12);
        Assert.Equal(1, DensityMatrix.Purity(density), 12);
    }

    [Fact]
    public void Entanglement_ConcurrenceSeparatesBellFromProduct()
    {
        var root = 1.0 / Math.Sqrt(2);
        Complex[] bell = [new(root, 0), Complex.Zero, Complex.Zero, new(root, 0)];
        Complex[] product = [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero];

        Assert.Equal(1, Entanglement.PureConcurrence(bell), 12);
        Assert.Equal(0, Entanglement.PureConcurrence(product), 12);
    }

    [Fact]
    public void Distinguishability_FidelityAndTraceDistanceRecallOrthogonality()
    {
        Complex[] zero = [Complex.One, Complex.Zero];
        Complex[] one = [Complex.Zero, Complex.One];

        Assert.Equal(1, DensityMatrix.PureFidelity(zero, zero), 12);
        Assert.Equal(0, DensityMatrix.PureFidelity(zero, one), 12);
        Assert.Equal(1, DensityMatrix.TraceDistance(ProjectZero, PureOne), 12);
        Assert.Equal(0, DensityMatrix.TraceDistance(ProjectZero, ProjectZero), 12);
        Assert.Equal(0.5, DensityMatrix.Purity(QuantumInformation.MaximallyMixed), 12);
    }

    [Fact]
    public void AmplitudeDamping_DecaysExcitationAndPreservesTrace()
    {
        var damped = AmplitudeDamping.Apply(PureOne, 0.25);

        Assert.Equal(0.25, damped[0][0].Real, 12);
        Assert.Equal(0.75, damped[1][1].Real, 12);
        Assert.Equal(1, damped[0][0].Real + damped[1][1].Real, 12);
        Assert.Equal(0.625, DensityMatrix.Purity(damped), 12);
    }
}
