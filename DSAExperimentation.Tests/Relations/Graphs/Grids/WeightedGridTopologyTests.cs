using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.Grids;

public sealed partial class WeightedGridTopologyTests
{
    [Fact]
    public void GetEdges_ExposesTheNodesOwnWeightedEdges()
    {
        var nodes = WeightedGrid.Build(2, 2);

        var edges = WeightedGridTopology.GetEdges(nodes[new(0, 0)]);

        Assert.Equal(2, edges.Count);
    }

    [Fact]
    public void GetEdges_CellWithNoNeighbours_ReturnsNone()
    {
        var nodes = WeightedGrid.Build(1, 1);

        Assert.Equal(0, WeightedGridTopology.GetEdges(nodes[new(0, 0)]).Count);
    }
}
