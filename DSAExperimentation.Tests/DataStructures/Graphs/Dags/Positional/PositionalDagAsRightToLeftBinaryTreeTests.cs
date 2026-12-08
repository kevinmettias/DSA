using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Positional;

// Configuring a positional DAG as a right-to-left binary tree checks what the DAG has not already: a child at a
// position other than 0 or 1, a shared descendant and two roots are each refused, and the root is the vertex no
// edge reaches. A cycle never gets this far - the DAG refused it when it was made. The contract suite holds the
// reads to the model.
public sealed partial class PositionalDagAsRightToLeftBinaryTreeTests
{
    [Fact]
    public void PositionalDagAsRightToLeftBinaryTree_AChildAtPositionTwo_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Configured(2, [(0, 1, 2)]));

    [Fact]
    public void PositionalDagAsRightToLeftBinaryTree_ASharedDescendant_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Configured(4, [(0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0)]));

    [Fact]
    public void PositionalDagAsRightToLeftBinaryTree_TwoRoots_AreRefused() =>
        Assert.Throws<ArgumentException>(() => Configured(3, [(0, 1, 0)]));

    [Fact]
    public void Root_IsTheVertexNoEdgeReaches() => Assert.Equal(2, Configured(3, [(2, 0, 0), (2, 1, 1)]).Root);

    [Fact]
    public void Successors_HoldTheRightChildFirst()
    {
        var children = Configured(3, [(2, 0, 0), (2, 1, 1)]).Successors(2);

        Assert.Equal([1, 0], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_ReadsTheRightChildAtSlotOne() => Assert.Equal(1, Configured(3, [(2, 0, 0), (2, 1, 1)]).SlotsOf(2).ChildIn(1));

    private static PositionalDagAsRightToLeftBinaryTree Configured(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(new PositionalDag(new PositionalGraph(vertexCount, edges)));
}
