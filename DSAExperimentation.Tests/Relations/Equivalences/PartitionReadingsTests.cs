using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Equivalences;

// The partition readings over the hard-coded disjoint sets; the contract suite runs every implementation, so the
// readings hold over all of them. The component count is the elements that represent their own set; the first
// redundant edge is the first whose ends an earlier edge already joined.
public sealed partial class PartitionReadingsTests
{
    [Fact]
    public void ComponentCountAfter_TwoUnionsOverFiveElements_IsThree() =>
        Assert.Equal(3, PartitionReadings.ComponentCountAfter(new DisjointSet(5), [(0, 1), (3, 4)]));

    [Fact]
    public void FirstRedundantEdge_ATriangle_IsItsThirdEdge() =>
        Assert.Equal(2, PartitionReadings.FirstRedundantEdge(new DisjointSet(3), [(0, 1), (0, 2), (1, 2)]));

    [Fact]
    public void FirstRedundantEdge_ASelfLoopFirst_IsTheFirstEdge() =>
        Assert.Equal(0, PartitionReadings.FirstRedundantEdge(new DisjointSet(2), [(1, 1), (0, 1)]));

    [Fact]
    public void FirstRedundantEdge_AForest_IsNone() =>
        Assert.Equal(-1, PartitionReadings.FirstRedundantEdge(new DisjointSet(4), [(0, 1), (2, 3), (1, 2)]));
}
