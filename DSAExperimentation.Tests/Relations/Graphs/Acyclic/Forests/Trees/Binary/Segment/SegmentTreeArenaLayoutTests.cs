using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The arena layout both segment-tree witnesses read, held to SegmentRange.Split's own children: an
// internal node leads to its two split children in order, and a leaf leads nowhere.
public sealed partial class SegmentTreeArenaLayoutTests
{
    private const int LeafCount = 4;

    [Fact]
    public void Successors_InternalNode_LeadsToItsSplitChildrenInOrder()
    {
        var layout = new SegmentTreeArenaLayout(LeafCount);

        Assert.Equal([1, 2], ChildrenOf(layout, 0));
        Assert.Equal([3, 4], ChildrenOf(layout, 1));
        Assert.Equal([5, 6], ChildrenOf(layout, 2));
    }

    [Fact]
    public void Successors_Leaf_LeadsNowhere()
    {
        var layout = new SegmentTreeArenaLayout(LeafCount);

        for (var node = 3; node <= 6; node++)
        {
            Assert.Empty(ChildrenOf(layout, node));
        }
    }

    private static int[] ChildrenOf(SegmentTreeArenaLayout layout, int node)
    {
        var children = layout.Successors(node);
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index);
        }

        return ids;
    }
}
