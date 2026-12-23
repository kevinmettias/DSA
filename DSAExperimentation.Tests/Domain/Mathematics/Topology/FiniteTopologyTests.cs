using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class FiniteTopologyTests
{
    [Fact]
    public void FiniteTopology_InteriorAndClosureOverFiniteTopology()
    {

        int[] opens = [0, 0b01, 0b11];
        Assert.True(FiniteTopology.IsTopology(0b11, opens));
        Assert.Equal(0b01, FiniteTopology.Interior(0b01, opens));
        Assert.Equal(0b11, FiniteTopology.Closure(0b01, 0b11, opens));
    }
}
