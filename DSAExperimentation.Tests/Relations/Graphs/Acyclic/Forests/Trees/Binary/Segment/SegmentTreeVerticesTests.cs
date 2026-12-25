using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The segment tree's live node indices as a dense universe, held to the bijection and to the node set
// SegmentRange.Split's recursion visits: an index names one live node, a live node names one index, and
// an arena slot the recursion never visits is not a vertex.
public sealed partial class SegmentTreeVerticesTests
{
    public static TheoryData<int> LeafCounts => new() { 1, 2, 5, 6 };

    [Theory]
    [MemberData(nameof(LeafCounts))]
    public void Count_IsTheLiveArenaNodes(int leafCount) =>
        Assert.Equal(SegmentTreeArenas.Ranges(leafCount).Count, new SegmentTreeVertices(leafCount).Count);

    [Theory]
    [MemberData(nameof(LeafCounts))]
    public void IndexOf_OfVertexAt_IsTheIndex(int leafCount)
    {
        var vertices = new SegmentTreeVertices(leafCount);

        for (var index = 0; index < vertices.Count; index++)
        {
            Assert.Equal(index, vertices.IndexOf(vertices.VertexAt(index)));
        }
    }

    [Theory]
    [MemberData(nameof(LeafCounts))]
    public void VertexAt_OfIndexOf_IsTheLiveNode(int leafCount)
    {
        var vertices = new SegmentTreeVertices(leafCount);
        var live = SegmentTreeArenas.Ranges(leafCount).Keys.OrderBy(node => node).ToList();

        foreach (var node in live)
        {
            Assert.Equal(node, vertices.VertexAt(vertices.IndexOf(node)));
        }
    }

    // For six leaves the split recursion leaves arena slots 9 and 10 unused between live ones, so a
    // rank given to an unused slot would answer a vertex where the contract says none exists.
    [Fact]
    public void IndexOf_UnusedArenaSlot_IsNotAVertex()
    {
        var vertices = new SegmentTreeVertices(6);

        Assert.Equal(-1, vertices.IndexOf(9));
        Assert.Equal(-1, vertices.IndexOf(10));
        Assert.Equal(-1, vertices.IndexOf(60));
        Assert.Equal(-1, vertices.IndexOf(-1));
    }

    [Fact]
    public void VertexAt_PastTheLastLiveNode_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SegmentTreeVertices(6).VertexAt(11));
}
