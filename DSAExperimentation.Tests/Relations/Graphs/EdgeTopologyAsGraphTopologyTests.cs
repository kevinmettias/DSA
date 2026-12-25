using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs;

public sealed partial class EdgeTopologyAsGraphTopologyTests
{
    private static WeightedGridNode Cell(int row, int col) => new(row, col);

    [Fact]
    public void GetChildren_ProjectsAnEdgeTopologyOntoItsTargetsAlone()
    {
        var nodes = WeightedGrid.Build(2, 2);

        var children = EdgeTopologyAsGraphTopology<
            WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int>.GetChildren(nodes[new(0, 0)]);

        Assert.Equal(2, children.Count);
        Assert.Equal(
            [(0, 1), (1, 0)],
            Enumerable.Range(0, children.Count).Select(i => (children.Get(i).Row, children.Get(i).Col)).OrderBy(t => t));
    }

    [Fact]
    public void GetChildren_CountMatchesTheUnderlyingEdgeCount()
    {
        var nodes = WeightedGrid.Build(3, 3);
        var node = nodes[new(1, 1)];

        var children = EdgeTopologyAsGraphTopology<
            WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int>.GetChildren(node);

        Assert.Equal(WeightedGridTopology.GetEdges(node).Count, children.Count);
    }

    [Fact]
    public void GetChildren_NodeWithNoEdges_ReturnsNone()
    {
        var node = Cell(9, 9);

        var children = EdgeTopologyAsGraphTopology<
            WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int>.GetChildren(node);

        Assert.Equal(0, children.Count);
    }
}
