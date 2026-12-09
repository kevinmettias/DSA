using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The node graph reads each neighbor through its own node, as its Id.
public sealed partial class NodeSuccessorsTests
{
    private static readonly (int From, int To)[] Edges = [(0, 3), (0, 1), (2, 0), (0, 2)];

    [Fact]
    public void Of_AnEdgeIntoVertexZero_ReadsItsId() => Assert.Equal(0, NodeSuccessors.Of(4, Edges).Successors(2).Get(0));

    [Fact]
    public void Successors_OfVertexZero_HasItsThreeEdges() => Assert.Equal(3, NodeSuccessors.Of(4, Edges).Successors(0).Count);
}
