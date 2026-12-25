using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The jump pointers beyond the contract suite: a deep node rises to a shallow one's level by a distance of many bits.
public sealed partial class JumpPointerAncestorsTests
{
    // 0 -> [1, 2], 1 -> [3, 4], 2 -> [5], 3 -> [6].
    private static readonly int[] SampleParents = [-1, 0, 0, 1, 1, 2, 3];

    private const int ChainLength = 1_000;

    [Fact]
    public void Find_ADeepNodeAndAShallowOne_LiftsTheDeepOneByEveryBit() =>
        Assert.Equal(3, new JumpPointerAncestors(Tour([.. Enumerable.Range(-1, ChainLength)])).Find(ChainLength - 1, 3));

    [Fact]
    public void Count_IsTheTreesNodes() => Assert.Equal(SampleParents.Length, new JumpPointerAncestors(Tour(SampleParents)).Count);

    private static PreOrderTour Tour(int[] parents)
    {
        var nodes = ParentArrayTree.Build(parents);

        return PreOrderTour.Build(nodes[0], nodes.Length);
    }
}
