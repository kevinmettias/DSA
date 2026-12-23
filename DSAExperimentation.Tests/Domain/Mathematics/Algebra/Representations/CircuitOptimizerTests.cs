using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class CircuitOptimizerTests
{
[Fact]
    public void CircuitOptimizer_CancelsAdjacentInvolutions()
    {
        CircuitGate[] gates =
        [
            new("H", 0),
            new("H", 0),
            new("X", 1),
            new("CNOT", 1, 0),
            new("CNOT", 1, 0),
        ];
        var simplified = CircuitOptimizer.CancelAdjacentInvolutions(gates);

        Assert.Single(simplified);
        Assert.Equal("X", simplified[0].Kind);
        Assert.Throws<ArgumentException>(() =>
            CircuitOptimizer.CancelAdjacentInvolutions([new("T", 0)]));
    }
}
