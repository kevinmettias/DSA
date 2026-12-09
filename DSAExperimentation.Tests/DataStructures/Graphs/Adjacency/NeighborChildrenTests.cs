using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// A neighbor view counts a node's neighbors and reads each one's Id.
public sealed partial class NeighborChildrenTests
{
    [Fact]
    public void Count_TwoNeighbors_IsTwo() => Assert.Equal(2, new NeighborChildren([new AdjacencyNode(4), new AdjacencyNode(9)]).Count);

    [Fact]
    public void Get_TheSecondNeighbor_IsItsId() => Assert.Equal(9, new NeighborChildren([new AdjacencyNode(4), new AdjacencyNode(9)]).Get(1));
}
