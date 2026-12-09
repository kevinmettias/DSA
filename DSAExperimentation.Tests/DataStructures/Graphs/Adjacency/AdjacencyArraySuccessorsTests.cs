using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The arrays keep each vertex's targets in edge order, and a vertex with no edges has an empty array.
public sealed partial class AdjacencyArraySuccessorsTests
{
    private static readonly (int From, int To)[] Edges = [(0, 3), (0, 1), (2, 0), (0, 2)];

    [Fact]
    public void Of_ThreeEdgesFromOneVertex_KeepsThemInEdgeOrder()
    {
        var children = AdjacencyArraySuccessors.Of(4, Edges).Successors(0);

        Assert.Equal([3, 1, 2], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_AVertexWithNoEdges_IsEmpty() => Assert.Equal(0, AdjacencyArraySuccessors.Of(4, Edges).Successors(3).Count);
}
