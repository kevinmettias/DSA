using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class SpatialLogicTests
{
    [Fact]
    public void SpatialLogic_InteriorAndClosureOverFiniteTopology()
    {

        int[] opens = [0, 0b01, 0b11];
        Assert.True(SpatialLogic.IsTopology(0b11, opens));
        Assert.Equal(0b01, SpatialLogic.Interior(0b01, opens));
        Assert.Equal(0b11, SpatialLogic.Closure(0b01, 0b11, opens));
    }
}
