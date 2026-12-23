using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class LocalHamiltonianTests
{
    [Fact]
    public void GroundEnergy_SingleQubitPauliTermsMatchKnownSpectra()
    {
        Assert.Equal(-1, LocalHamiltonian.GroundEnergy(1, [new PauliTerm(1, [PauliOperator.Z])]), 12);
        Assert.Equal(-1, LocalHamiltonian.GroundEnergy(1, [new PauliTerm(1, [PauliOperator.X])]), 12);
        Assert.Equal(-2, LocalHamiltonian.GroundEnergy(1, [new PauliTerm(2, [PauliOperator.Y])]), 12);
    }

    [Fact]
    public void GroundEnergy_TwoQubitHamiltonianMatchesExactLowestEigenvalue()
    {
        // Z⊗Z + X⊗I has spectrum {-sqrt(2), -sqrt(2), sqrt(2), sqrt(2)}.
        var ground = LocalHamiltonian.GroundEnergy(2,
        [
            new PauliTerm(1, [PauliOperator.Z, PauliOperator.Z]),
            new PauliTerm(1, [PauliOperator.X, PauliOperator.Identity]),
        ]);

        Assert.Equal(-Math.Sqrt(2), ground, 7);
    }
}
