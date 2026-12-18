using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// CompressedPredecessors over a two-edge path given both ways: its build and its one question; the predecessor contract
// suite holds the law over seeded graphs.
public sealed partial class CompressedPredecessorsTests
{
    private static readonly int[] MiddleSources = [0, 2];

    [Fact]
    public void Of_APath_GivesTheMiddleBothEnds() => Assert.Equal(MiddleSources, Sources(Build().Predecessors(1)));

    [Fact]
    public void Predecessors_AnEnd_IsItsOneNeighbour() => Assert.Equal([1], Sources(Build().Predecessors(0)));

    private static CompressedPredecessors Build() =>
        CompressedPredecessors.Of<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>(PathOfThree.Successors(), PathOfThree.VertexCount);

    private static int[] Sources(OffsetChildren children) => [.. Enumerable.Range(0, children.Count).Select(children.Get).Order()];
}
