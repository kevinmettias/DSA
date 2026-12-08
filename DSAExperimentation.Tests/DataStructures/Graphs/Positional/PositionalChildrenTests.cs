using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// A positional-graph vertex's children: as many as its edges, in position order.
public sealed partial class PositionalChildrenTests
{
    private static readonly PositionalGraph Graph = new(4, [(0, 3, 4), (0, 1, 1), (0, 2, 2)]);

    [Fact]
    public void Count_IsTheVertexsOutDegree() => Assert.Equal(3, new PositionalChildren(Graph, 0).Count);

    [Fact]
    public void Get_ReadsTheChildrenInPositionOrder()
    {
        var children = new PositionalChildren(Graph, 0);

        Assert.Equal([1, 2, 3], Enumerable.Range(0, children.Count).Select(children.Get));
    }
}
