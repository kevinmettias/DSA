using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class PartitionFunctionTests
{
    [Fact]
    public void PartitionFunction_GivesTheFreeEnergy()
    {
        var partition = PartitionFunction.PartitionFromDensity([(0, 1), (1, 1)], Math.Log(2));
        Assert.Equal(1.5, partition, 9);
        Assert.Equal(-Math.Log(1.5), PartitionFunction.FreeEnergy(1.5, 1.0), 9);
    }
}
