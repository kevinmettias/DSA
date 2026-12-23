using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class GateCircuitTests
{
[Fact]
    public void CircuitDag_BellStateAndDepth()
    {
        var circuit = new GateCircuit(2,
        [
            new CircuitGate("H", 0),
            new CircuitGate("CNOT", 1, 0),
        ]);

        Assert.Equal(2, circuit.Depth);
        var state = circuit.Run();
        Assert.Equal(0.5, StateVectorSimulation.Probability(state, 0), 12);
        Assert.Equal(0.5, StateVectorSimulation.Probability(state, 3), 12);
    }
}
