using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;

// The last step checks nothing: every condition was settled below it, so it only binds the order the children are
// read in, right child first, and states the contract that order satisfies. The reads are the same ones
// PositionalDagAsRightToLeftBinaryTree answers, reached one condition at a time.
public sealed partial class PositionalRightToLeftBinaryTreeTests
{
    [Fact]
    public void Root_IsTheVertexNoEdgeReaches() => Assert.Equal(2, Ordered(3, [(2, 0, 0), (2, 1, 1)]).Root);

    [Fact]
    public void Successors_HoldTheRightChildFirst()
    {
        var children = Ordered(3, [(2, 0, 0), (2, 1, 1)]).Successors(2);

        Assert.Equal([1, 0], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_ReadsTheRightChildAtSlotOne() => Assert.Equal(1, Ordered(3, [(2, 0, 0), (2, 1, 1)]).SlotsOf(2).ChildIn(1));

    [Fact]
    public void PositionalRightToLeftBinaryTree_NoTree_IsRefused() =>
        Assert.Throws<ArgumentNullException>(() => new PositionalRightToLeftBinaryTree(null!));

    private static PositionalRightToLeftBinaryTree Ordered(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(new PositionalSidedBinaryTree(new PositionalBinaryTree(new PositionalRootedTree(
            new PositionalForest(new PositionalDag(new PositionalGraph(vertexCount, edges)))))));
}
