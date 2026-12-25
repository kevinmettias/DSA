using DSAExperimentation.Transformations.LinearMaps.Channels;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Channels;

public sealed class ErasureCapacityTests
{
    [Fact]
    public void ErasureCapacity_SeparatesQuantumFromClassicalCapacities()
    {
        Assert.Equal(0.8, ErasureCapacity.QuantumCapacity(new(0.1)), 12);
        Assert.Equal(0, ErasureCapacity.QuantumCapacity(new(0.6)), 12);
        Assert.Equal(0.9, ErasureCapacity.ClassicalCapacity(new(0.1)), 12);
        Assert.Equal(0.8, ErasureCapacity.CoherentInformation(new(0.1)), 12);
        Assert.Equal(-0.2, ErasureCapacity.CoherentInformation(new(0.6)), 12);
    }
}
