using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ChshGameTests
{
    [Fact]
    public void ChshGame_SeparatesQuantumFromClassicalValue()
    {
        Assert.Equal(0.75, ChshGame.ClassicalValue, 12);
        Assert.Equal(Math.Pow(Math.Cos(Math.PI / 8), 2), ChshGame.QuantumValue, 12);
        Assert.Equal(0.5 + (TsirelsonBound.ClassicalValue / 8), ChshGame.ClassicalValue, 12);
    }
}
