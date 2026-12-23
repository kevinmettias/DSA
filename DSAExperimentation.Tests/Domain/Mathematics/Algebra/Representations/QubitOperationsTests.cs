using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Pauli matrices square to I and anticommute, and the Born rule gives uniform outcomes for |+>.
public sealed class QubitOperationsTests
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
    public void BornProbability_AndTensorProduct_MatchQubitLaws()
    {
        var plus = QubitOperations.PlusState;

        Assert.Equal(1.0, QubitOperations.NormSquared(plus), 12);
        Assert.Equal(0.5, QubitOperations.BornProbability(plus, QubitOperations.ZeroState), 12);
        Assert.Equal(0.5, QubitOperations.BornProbability(plus, QubitOperations.OneState), 12);
        Assert.Equal(4, QubitOperations.TensorProduct(QubitOperations.ZeroState, QubitOperations.OneState).Length);
    }
}
