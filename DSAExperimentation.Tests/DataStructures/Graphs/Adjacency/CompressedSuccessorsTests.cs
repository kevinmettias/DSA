using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The compressed runs keep each vertex's targets in edge order, and a vertex with no edges has an empty run.
public sealed partial class CompressedSuccessorsTests
{
    private static readonly (int From, int To)[] Edges = [(0, 3), (0, 1), (2, 0), (0, 2)];

    [Fact]
    public void Of_ThreeEdgesFromOneVertex_KeepsThemInEdgeOrder()
    {
        var children = CompressedSuccessors.Of(4, Edges).Successors(0);

        Assert.Equal([3, 1, 2], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_AVertexWithNoEdges_IsEmpty() => Assert.Equal(0, CompressedSuccessors.Of(4, Edges).Successors(1).Count);
}
