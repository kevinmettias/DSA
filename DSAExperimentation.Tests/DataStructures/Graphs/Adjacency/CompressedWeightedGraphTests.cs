using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The compressed weighted graph keeps each vertex's edges as one run, in the order given, and refuses an edge
// that leaves it.
public sealed partial class CompressedWeightedGraphTests
{
    private static readonly CompressedWeightedGraph<int> Graph = new(3, [(1, 2, 7), (0, 1, 5), (1, 0, 4)]);

    [Fact]
    public void OutDegreeOf_CountsTheVertexsEdges() => Assert.Equal(2, Graph.OutDegreeOf(1));

    [Fact]
    public void EdgeOf_KeepsTheGivenOrderWithinAVertex() => Assert.Equal((4, 0), Graph.EdgeOf(1, 1));

    [Fact]
    public void VertexCount_IsTheCountGiven() => Assert.Equal(3, Graph.VertexCount);

    [Fact]
    public void CompressedWeightedGraph_AnEdgeLeavingTheGraph_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new CompressedWeightedGraph<int>(2, [(0, 2, 1)]));
}
