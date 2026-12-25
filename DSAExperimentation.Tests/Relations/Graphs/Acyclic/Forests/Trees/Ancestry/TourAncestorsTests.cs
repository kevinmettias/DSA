using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The tour beyond the contract suite: whatever builds the range minimum is handed a parent position for every tour
// position, and the answer is the node at the least of them.
public sealed partial class TourAncestorsTests
{
    // 0 -> [1, 2], 1 -> [3, 4], 2 -> [5], 3 -> [6].
    private static readonly int[] SampleParents = [-1, 0, 0, 1, 1, 2, 3];

    [Fact]
    public void TourAncestors_TheBuiltRange_SpansEveryTourPosition()
    {
        var built = 0;

        _ = new TourAncestors<SparseTable<int, Minimum<int>>>(Tour(SampleParents), positions =>
        {
            built = positions.Count;
            return new SparseTable<int, Minimum<int>>(positions);
        });

        Assert.Equal(SampleParents.Length, built);
    }

    [Fact]
    public void Find_NodesInSiblingSubtrees_IsWhereTheirPathsMeet() =>
        Assert.Equal(1, new TourAncestors<SparseTable<int, Minimum<int>>>(Tour(SampleParents), positions => new(positions)).Find(6, 4));

    [Fact]
    public void Count_IsTheTreesNodes() =>
        Assert.Equal(SampleParents.Length, new TourAncestors<SparseTable<int, Minimum<int>>>(Tour(SampleParents), positions => new(positions)).Count);

    private static PreOrderTour Tour(int[] parents)
    {
        var nodes = ParentArrayTree.Build(parents);

        return PreOrderTour.Build(nodes[0], nodes.Length);
    }
}
