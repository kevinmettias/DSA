using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ChshGameTests
{
    [Fact]
    public void ChshGame_SeparatesQuantumFromClassicalValue()
    {
        Assert.True(ChshGame.QuantumValue > ChshGame.ClassicalValue);
        Assert.Equal(0.75, ChshGame.ClassicalValue, 12);
    }
}
