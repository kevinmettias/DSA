using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Quantum circuit DAG execution, the quantum Fourier transform and the Shor reduction witness.
public sealed class QuantumCircuitsTests
{
    [Fact]
    public void CircuitDag_BellStateAndDepth()
    {
        var circuit = new QuantumCircuit(2,
        [
            new QuantumGate("H", 0),
            new QuantumGate("CNOT", 1, 0),
        ]);

        Assert.Equal(2, circuit.Depth);
        var state = circuit.Run();
        Assert.Equal(0.5, QuantumComputing.Probability(state, 0), 12);
        Assert.Equal(0.5, QuantumComputing.Probability(state, 3), 12);
    }

    [Fact]
    public void FourierTransform_InvertsAndMapsZeroToUniform()
    {
        Complex[] zero = [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero];
        var uniform = QuantumFourierTransform.Apply(zero);
        Assert.All(uniform, value => Assert.Equal(0.5, value.Magnitude, 12));

        Complex[] signal = [new(1, 0), new(2, 1), new(0, 0), new(3, -1)];
        var restored = QuantumFourierTransform.Inverse(QuantumFourierTransform.Apply(signal));
        for (var index = 0; index < signal.Length; index++)
        {
            Assert.Equal(signal[index].Real, restored[index].Real, 10);
            Assert.Equal(signal[index].Imaginary, restored[index].Imaginary, 10);
        }
    }

    [Fact]
    public void ShorFactor_UsesExistingFactorization() =>
        Assert.Equal([3L, 5L], ShorReduction.Factor(15));

    [Fact]
    public void UniversalGateSet_ListsCliffordTAndSolovayKitaev()
    {
        Assert.Contains("H", UniversalGateSets.CliffordT);
        Assert.Contains("T", UniversalGateSets.CliffordT);
        Assert.Contains("CNOT", UniversalGateSets.CliffordT);
        Assert.NotEmpty(UniversalGateSets.SolovayKitaev);
    }
}
