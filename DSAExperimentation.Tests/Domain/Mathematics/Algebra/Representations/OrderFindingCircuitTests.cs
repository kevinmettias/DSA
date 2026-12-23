using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class OrderFindingCircuitTests
{
[Fact]
    public void OrderFindingCircuit_ProducesPeaksAtMultiplesOfTheOrder()
    {
        const int modulus = 15;
        const int precisionBits = 4;
        var state = OrderFindingCircuit.Run(7, modulus, precisionBits);
        var probabilities = OrderFindingCircuit.ControlProbabilities(state, modulus, precisionBits);

        Assert.Equal(1, probabilities.Sum(), 9);
        var peakMass = probabilities[4] + probabilities[8] + probabilities[12];
        Assert.True(peakMass > 0.6, $"Expected peaks at multiples of order 4, got mass {peakMass}.");
    }

[Fact]
    public void OrderFindingCircuit_RejectsNonCoprimeBase()
    {
        Assert.Throws<ArgumentException>(() => OrderFindingCircuit.Run(5, 15));
    }
}
