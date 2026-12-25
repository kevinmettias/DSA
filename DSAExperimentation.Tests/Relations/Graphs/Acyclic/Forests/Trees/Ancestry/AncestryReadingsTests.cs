using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// A path's length is the two depths less twice the ancestor's: across the root, within one branch, and from a node
// to itself.
public sealed partial class AncestryReadingsTests
{
    // 0 -> [1, 2], 1 -> [3, 4], 2 -> [5], 3 -> [6].
    private static readonly int[] SampleParents = [-1, 0, 0, 1, 1, 2, 3];

    [Fact]
    public void DistancesOf_PairsAcrossAndWithinBranches_AreTheirPathLengths()
    {
        var nodes = ParentArrayTree.Build(SampleParents);
        var tour = PreOrderTour.Build(nodes[0], nodes.Length);

        Assert.Equal([5, 3, 0], AncestryReadings.DistancesOf(new JumpPointerAncestors(tour), tour, [(6, 5), (6, 4), (2, 2)]));
    }
}
