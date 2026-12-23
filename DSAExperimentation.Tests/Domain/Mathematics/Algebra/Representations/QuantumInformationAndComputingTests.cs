using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Quantum information (entropy, channel, CHSH, repetition code) and quantum circuit algorithms.
public sealed class QuantumInformationAndComputingTests
{
    [Fact]
    public void VonNeumannEntropy_IsZeroOnPureAndOneOnMaximallyMixed()
    {
        Assert.Equal(0.0, QuantumInformation.VonNeumannEntropy(QuantumInformation.PureZero), 12);
        Assert.Equal(1.0, QuantumInformation.VonNeumannEntropy(QuantumInformation.MaximallyMixed), 12);

        var depolarized = QuantumInformation.Depolarizing(QuantumInformation.PureZero, 1.0);
        Assert.Equal(1.0, QuantumInformation.VonNeumannEntropy(depolarized), 12);
        Assert.Equal(1.0, depolarized[0][0].Real + depolarized[1][1].Real, 12);
    }

    [Fact]
    public void ChshAndBitFlipCode_HoldTheirLaws()
    {
        Assert.True(ChshGame.QuantumValue > ChshGame.ClassicalValue);
        Assert.Equal(0.75, ChshGame.ClassicalValue, 12);

        Assert.Equal([0, 0], BitFlipCode.Syndrome(BitFlipCode.Encode(true)));
        Assert.Equal([1, 0], BitFlipCode.Syndrome([false, true, true]));
        Assert.Equal([0, 1], BitFlipCode.Syndrome([true, true, false]));

        foreach (var logical in new[] { false, true })
        {
            var encoded = BitFlipCode.Encode(logical);
            Assert.Equal(logical, BitFlipCode.Decode(encoded));
            if (logical)
            {
                Assert.True(BitFlipCode.Decode([false, true, true]));
                Assert.True(BitFlipCode.Decode([true, false, true]));
            }
            else
            {
                Assert.False(BitFlipCode.Decode([true, false, false]));
                Assert.False(BitFlipCode.Decode([false, true, false]));
            }
        }
    }

    [Fact]
    public void BellState_GroverAndDeutschJozsa_BehaveOverTheStateVector()
    {
        var bell = QuantumComputing.BellState();
        Assert.Equal(0.5, QuantumComputing.Probability(bell, 0), 12);
        Assert.Equal(0.5, QuantumComputing.Probability(bell, 3), 12);
        Assert.Equal(Complex.Zero, bell[1]);

        var grover = QuantumComputing.Grover(2, 2);
        Assert.True(QuantumComputing.Probability(grover, 2) > 0.9);

        Assert.True(QuantumComputing.DeutschJozsaIsConstant(_ => true));
        Assert.True(QuantumComputing.DeutschJozsaIsConstant(_ => false));
        Assert.False(QuantumComputing.DeutschJozsaIsConstant(x => x == 1));
    }
}
