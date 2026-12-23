using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ErasureCapacityTests
{
    [Fact]
    public void ErasureCapacity_SeparatesQuantumFromClassicalCapacities()
    {
        Assert.Equal(0.8, ErasureCapacity.QuantumCapacity(0.1), 12);
        Assert.Equal(0, ErasureCapacity.QuantumCapacity(0.6), 12);
        Assert.Equal(0.9, ErasureCapacity.ClassicalCapacity(0.1), 12);
        Assert.Equal(0.8, ErasureCapacity.CoherentInformation(0.1), 12);
        Assert.Equal(-0.2, ErasureCapacity.CoherentInformation(0.6), 12);
    }
}
