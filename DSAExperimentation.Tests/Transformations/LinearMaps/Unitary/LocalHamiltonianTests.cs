using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Spectra;
using DSAExperimentation.Transformations.LinearMaps.Unitary;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Unitary;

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

    // An open chain of n spins with coupling J along Z and a field h along X turns into n free particles (Lieb, Schultz and Mattis;
    // Pfeuty), whose energies are the singular values of the matrix with h on its diagonal and J beneath it.
    [Theory]
    [InlineData(2, 1.0, 1.0)]
    [InlineData(5, 1.0, 0.4)]
    [InlineData(7, 0.7, 1.3)]
    public void AChainInATransverseField_HasTheEnergyOfFreeParticles(int spins, double coupling, double field)
    {
        PauliTerm[] terms =
        [
            .. Enumerable.Range(0, spins).Select(spin => On(spins, -field, PauliOperator.X, spin)),
            .. Enumerable.Range(0, spins - 1).Select(spin => On(spins, -coupling, PauliOperator.Z, spin, spin + 1)),
        ];
        var free = SingularValues.Of(RealMatrix.Tabulate(spins, spins, (row, column) => row == column ? field : row == column + 1 ? coupling : 0));

        Assert.Equal(-free.Values.Sum(), LocalHamiltonian.GroundEnergy(spins, terms), 10);
    }

    // Rings of four and six spins with equal coupling in all directions; -8 is exact, and the longer ring's energy is 1 + √13 pairs.
    [Theory]
    [InlineData(4, -8.0)]
    [InlineData(6, -11.211102550927978)]
    public void ARingWithExchange_HasItsKnownEnergy(int spins, double expected)
    {
        PauliTerm[] terms = [.. Enumerable.Range(0, spins).SelectMany(spin => new[] { PauliOperator.X, PauliOperator.Y, PauliOperator.Z }
            .Select(axis => On(spins, 1, axis, spin, (spin + 1) % spins)))];

        Assert.Equal(expected, LocalHamiltonian.GroundEnergy(spins, terms), 10);
    }

    // XY - YX on two spins and XYZ on three have complex matrices. The first has the levels -2, 0, 0 and 2, and any product of Pauli
    // operators has -1 and 1 equally often.
    [Fact]
    public void Energies_OfTermsWithComplexEntries_AreReal()
    {
        AssertLevels([-2, 0, 0, 2], LocalHamiltonian.Energies(2,
        [
            new PauliTerm(1, [PauliOperator.X, PauliOperator.Y]),
            new PauliTerm(-1, [PauliOperator.Y, PauliOperator.X]),
        ]));
        AssertLevels([-1, -1, -1, -1, 1, 1, 1, 1], LocalHamiltonian.Energies(3, [new PauliTerm(1, [PauliOperator.X, PauliOperator.Y, PauliOperator.Z])]));
        Assert.Throws<ArgumentException>(() => LocalHamiltonian.Energies(3, [new PauliTerm(1, [PauliOperator.X])]));

        static void AssertLevels(double[] expected, double[] actual)
        {
            Assert.Equal(expected.Length, actual.Length);
            Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 12));
        }
    }

    private static PauliTerm On(int qubitCount, double coefficient, PauliOperator @operator, params int[] qubits) =>
        new(coefficient, [.. Enumerable.Range(0, qubitCount).Select(qubit => qubits.Contains(qubit) ? @operator : PauliOperator.Identity)]);
}
