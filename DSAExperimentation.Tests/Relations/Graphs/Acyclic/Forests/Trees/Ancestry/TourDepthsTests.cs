using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The depths every climbing arm and the distance reading use: each node's distance from the root.
public sealed partial class TourDepthsTests
{
    // 0 -> [1, 2], 1 -> [3, 4], 2 -> [5], 3 -> [6].
    private static readonly int[] SampleParents = [-1, 0, 0, 1, 1, 2, 3];

    [Fact]
    public void Of_TheSample_IsEachNodesDistanceFromTheRoot() => Assert.Equal([0, 1, 1, 2, 2, 2, 3], TourDepths.Of(Tour(SampleParents)));

    private static PreOrderTour Tour(int[] parents)
    {
        var nodes = ParentArrayTree.Build(parents);

        return PreOrderTour.Build(nodes[0], nodes.Length);
    }
}
