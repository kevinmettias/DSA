using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class TsirelsonBoundTests
{
[Fact]
    public void TsirelsonBound_SeparatesQuantumFromClassicalChsh()
    {
        Assert.Equal(2, TsirelsonBound.ClassicalValue, 12);
        Assert.Equal(2 * Math.Sqrt(2), TsirelsonBound.QuantumValue, 12);
        Assert.True(TsirelsonBound.QuantumValue > TsirelsonBound.ClassicalValue);
        Assert.Equal(TsirelsonBound.QuantumValue, TsirelsonBound.Correlator(), 12);
    }
}
