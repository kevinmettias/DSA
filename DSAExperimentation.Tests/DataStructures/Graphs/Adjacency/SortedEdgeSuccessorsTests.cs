using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The sorted edge list keeps a source's targets in edge order, and a source with no edges finds an empty run between
// its neighbors' runs.
public sealed partial class SortedEdgeSuccessorsTests
{
    private static readonly (int From, int To)[] Edges = [(0, 3), (0, 1), (2, 0), (0, 2)];

    [Fact]
    public void Of_ThreeEdgesFromOneSource_KeepsThemInEdgeOrder()
    {
        var children = SortedEdgeSuccessors.Of(Edges).Successors(0);

        Assert.Equal([3, 1, 2], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_ASourceWithNoEdges_IsEmpty() => Assert.Equal(0, SortedEdgeSuccessors.Of(Edges).Successors(1).Count);
}
