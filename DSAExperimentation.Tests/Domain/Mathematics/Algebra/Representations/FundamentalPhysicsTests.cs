using DSAExperimentation.Domain.Mathematics.Algebra.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Quantum mechanics: Pauli matrices square to I and anticommute, the Born rule gives uniform
// outcomes for |+>, and qubit vectors satisfy the C² vector-space laws. General relativity: the
// static sphere spacetime has divergence-free Einstein tensor and Minkowski free fall is straight.
// Electromagnetism: F=dA equals B for the uniform magnetic connection and is gauge invariant.
// Standard model: S_3 characters are orthonormal and their dimensions match U17's Wedderburn blocks.
public sealed class FundamentalPhysicsTests
{
    [Fact]
    public void PauliMatrices_SquareToIdentityAndAnticommute()
    {
        Assert.Equal(ComplexMatrix2.Identity, QubitOperations.PauliX * QubitOperations.PauliX);
        Assert.Equal(ComplexMatrix2.Identity, QubitOperations.PauliY * QubitOperations.PauliY);
        Assert.Equal(ComplexMatrix2.Identity, QubitOperations.PauliZ * QubitOperations.PauliZ);
        Assert.Equal(
            ComplexMatrix2.Zero,
            (QubitOperations.PauliX * QubitOperations.PauliY) + (QubitOperations.PauliY * QubitOperations.PauliX));
        Assert.Equal(
            ComplexMatrix2.Zero,
            (QubitOperations.PauliX * QubitOperations.PauliZ) + (QubitOperations.PauliZ * QubitOperations.PauliX));
        Assert.Equal(
            ComplexMatrix2.Zero,
            (QubitOperations.PauliY * QubitOperations.PauliZ) + (QubitOperations.PauliZ * QubitOperations.PauliY));
        var hadamardSquared = QubitOperations.Hadamard * QubitOperations.Hadamard;
        Assert.Equal(1.0, hadamardSquared.A.Real, 12);
        Assert.Equal(0.0, hadamardSquared.B.Magnitude, 12);
        Assert.Equal(0.0, hadamardSquared.C.Magnitude, 12);
        Assert.Equal(1.0, hadamardSquared.D.Real, 12);
    }

    [Fact]
    public void BornRule_AndQubitVectorSpace_MatchQuantumLaws()
    {
        var plus = QubitOperations.PlusState;

        Assert.Equal(1.0, QubitOperations.NormSquared(plus), 12);
        Assert.Equal(0.5, QubitOperations.BornProbability(plus, QubitOperations.ZeroState), 12);
        Assert.Equal(0.5, QubitOperations.BornProbability(plus, QubitOperations.OneState), 12);

        ComplexVector vector = new(Complex.One, new Complex(0, 1));
        var scaled = QubitVectorSpace.Scale(vector, new Complex(2, 0));
        Assert.Equal(QubitVectorSpace.Combine(vector, vector), scaled);
        Assert.Equal(
            QubitVectorSpace.Identity,
            QubitVectorSpace.Combine(vector, QubitVectorSpace.Invert(vector)));
        Assert.Equal(4, QubitOperations.TensorProduct(QubitOperations.ZeroState, QubitOperations.OneState).Length);
    }

    [Fact]
    public void GeneralRelativity_EinsteinDivergenceAndFlatGeodesicHold()
    {
        Assert.True(GeneralRelativity.EinsteinTensorDivergenceVanishes(2.0, 1e-2));
        Assert.True(GeneralRelativity.FlatFreeFallIsStraight());
    }

    [Fact]
    public void Electromagnetism_FieldTensorIsGaugeInvariant()
    {
        var connection = Electromagnetism.UniformMagnetic(1.5);
        var shifted = connection.GaugeShift((x, y) => 2.0 * x, (x, y) => 2.0 * y);

        Assert.Equal(1.5, Electromagnetism.FieldTensor(connection, 0.3, 0.7), 4);
        Assert.Equal(
            Electromagnetism.FieldTensor(connection, 0.3, 0.7),
            Electromagnetism.FieldTensor(shifted, 0.3, 0.7),
            4);
    }

    [Fact]
    public void StandardModel_CharactersMatchRepresentations()
    {
        Assert.True(StandardModel.CharactersAreOrthonormal());
        Assert.Equal(
            SymmetricGroupThreeAlgebra<PrimeField<ModuloSeven>>.WedderburnBlockDimensions,
            StandardModel.Irreps.Select(irrep => irrep.Dimension));
    }
}
