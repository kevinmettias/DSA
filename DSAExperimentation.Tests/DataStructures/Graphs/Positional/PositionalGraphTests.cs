using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// The positional graph (program S): edges given in any order are read back in position order, a vertex may have
// any number of children and two parents, and an edge leaving the graph, a negative position or a repeated
// position at one vertex is refused.
public sealed partial class PositionalGraphTests
{
    private static readonly (int From, int To, int Position)[] Edges = [(0, 3, 5), (0, 1, 0), (0, 2, 2), (2, 3, 0)];

    [Fact]
    public void OutDegreeOf_CountsEveryEdgeLeavingTheVertex()
    {
        var graph = new PositionalGraph(4, Edges);

        Assert.Equal([3, 0, 1, 0], Enumerable.Range(0, 4).Select(graph.OutDegreeOf));
    }

    [Fact]
    public void TargetOf_ReadsTheTargetsInPositionOrder()
    {
        var graph = new PositionalGraph(4, Edges);

        Assert.Equal([1, 2, 3], Enumerable.Range(0, 3).Select(index => graph.TargetOf(0, index)));
    }

    [Fact]
    public void PositionOf_ReadsThePositionsInOrder()
    {
        var graph = new PositionalGraph(4, Edges);

        Assert.Equal([0, 2, 5], Enumerable.Range(0, 3).Select(index => graph.PositionOf(0, index)));
    }

    [Fact]
    public void PositionalGraph_AnEdgeLeavingTheGraph_IsRefusedNamingTheEdges() =>
        Assert.Equal("edges", Assert.Throws<ArgumentException>(() => new PositionalGraph(2, [(0, 2, 0)])).ParamName);

    [Fact]
    public void PositionalGraph_ANegativePosition_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalGraph(2, [(0, 1, -1)]));

    [Fact]
    public void PositionalGraph_ARepeatedPositionAtOneVertex_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalGraph(3, [(0, 1, 0), (0, 2, 0)]));

    [Fact]
    public void PositionalGraph_AWriteToTheCallersEdges_IsNotSeen()
    {
        (int From, int To, int Position)[] edges = [(0, 1, 0)];
        var graph = new PositionalGraph(2, edges);

        edges[0] = (0, 0, 1);

        Assert.Equal((1, 0), (graph.TargetOf(0, 0), graph.PositionOf(0, 0)));
    }
}
