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

    // XX + YY + ZZ is -3 on the singlet and 1 on the three triplet states, so its negative has a threefold
    // ground energy of -1. Repeated levels cost a root finder half or more of its digits.
    [Fact]
    public void GroundEnergy_IsAccurateForRepeatedLevels()
    {
        PauliTerm[] Exchange(double strength) =>
        [
            new(strength, [PauliOperator.X, PauliOperator.X]),
            new(strength, [PauliOperator.Y, PauliOperator.Y]),
            new(strength, [PauliOperator.Z, PauliOperator.Z]),
        ];

        Assert.Equal(-3, LocalHamiltonian.GroundEnergy(2, Exchange(1)), 12);
        Assert.Equal(-1, LocalHamiltonian.GroundEnergy(2, Exchange(-1)), 12);
        Assert.Equal(-Math.Sqrt(2), LocalHamiltonian.GroundEnergy(2,
        [
            new PauliTerm(1, [PauliOperator.Z, PauliOperator.Z]),
            new PauliTerm(1, [PauliOperator.X, PauliOperator.Identity]),
        ]), 12);
    }
}
