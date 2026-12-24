using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class DensityMatrixOperationsTests
{
[Fact]
    public void VonNeumannEntropy_IsZeroOnPureAndOneOnMaximallyMixed()
    {
        Assert.Equal(0.0, DensityMatrixOperations.VonNeumannEntropy(DensityMatrixOperations.PureZero), 12);
        Assert.Equal(1.0, DensityMatrixOperations.VonNeumannEntropy(DensityMatrixOperations.MaximallyMixed), 12);

        var depolarized = DensityMatrixOperations.Depolarizing(DensityMatrixOperations.PureZero, 1.0);
        Assert.Equal(1.0, DensityMatrixOperations.VonNeumannEntropy(depolarized), 12);
        Assert.Equal(1.0, depolarized[0][0].Real + depolarized[1][1].Real, 12);
    }

    [Fact]
    public void Depolarizing_OfTwoQubits_IsRefused() =>
        Assert.Throws<ArgumentException>(() => DensityMatrixOperations.Depolarizing(
            [.. Enumerable.Range(0, 4).Select(_ => new DSAExperimentation.Domain.Mathematics.Algebra.Rings.Complex[4])], 0.5));
}
