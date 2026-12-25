using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The edges of left and right child arrays: one per present child, absent children dropped.
public sealed partial class BinaryEdgesTests
{
    [Fact]
    public void Of_ListsOneEdgePerPresentChild() =>
        Assert.Equal([(0, 1), (0, 2)], BinaryEdges.Of([1, -1, -1], [2, -1, -1]));
}
