using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// SuccessorsAsPredecessors, the symmetric relation's own successors, over a two-edge path given both ways: its one question; the predecessor contract suite holds the
// law over seeded graphs.
public sealed partial class SuccessorsAsPredecessorsTests
{
    private static readonly int[] MiddleSources = [0, 2];

    [Fact]
    public void Predecessors_TheMiddle_IsBothEnds()
    {
        var parents = new SuccessorsAsPredecessors<int, WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>(PathOfThree.Successors()).Predecessors(1);

        Assert.Equal(MiddleSources, Enumerable.Range(0, parents.Count).Select(parents.Get).Order());
    }
}
