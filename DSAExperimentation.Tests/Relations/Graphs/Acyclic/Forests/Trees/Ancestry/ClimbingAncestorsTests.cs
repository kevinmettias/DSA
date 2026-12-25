using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The climb beyond the contract suite: two nodes in different branches meet at the root.
public sealed partial class ClimbingAncestorsTests
{
    // 0 -> [1, 2], 1 -> [3, 4], 2 -> [5], 3 -> [6].
    private static readonly int[] SampleParents = [-1, 0, 0, 1, 1, 2, 3];

    [Fact]
    public void Find_TwoBranches_MeetAtTheRoot() => Assert.Equal(0, new ClimbingAncestors(Tour(SampleParents)).Find(6, 5));

    [Fact]
    public void Count_IsTheTreesNodes() => Assert.Equal(SampleParents.Length, new ClimbingAncestors(Tour(SampleParents)).Count);

    private static PreOrderTour Tour(int[] parents)
    {
        var nodes = ParentArrayTree.Build(parents);

        return PreOrderTour.Build(nodes[0], nodes.Length);
    }
}
