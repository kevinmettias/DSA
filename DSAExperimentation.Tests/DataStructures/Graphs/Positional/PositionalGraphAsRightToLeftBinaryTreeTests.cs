using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// Configuring a positional graph as a right-to-left binary tree checks what the configuration binds: a child at
// a position other than 0 or 1, a vertex reached twice and a cycle are each refused, and the root is the vertex
// no edge reaches. The contract suite holds its reads to the model.
public sealed partial class PositionalGraphAsRightToLeftBinaryTreeTests
{
    [Fact]
    public void PositionalGraphAsRightToLeftBinaryTree_AChildAtPositionTwo_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(2, [(0, 1, 2)])));

    [Fact]
    public void PositionalGraphAsRightToLeftBinaryTree_AVertexReachedTwice_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(3, [(0, 2, 0), (1, 2, 0), (0, 1, 1)])));

    [Fact]
    public void PositionalGraphAsRightToLeftBinaryTree_ACycle_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(3, [(0, 1, 0), (1, 2, 0), (2, 1, 1)])));

    [Fact]
    public void Root_IsTheVertexNoEdgeReaches() =>
        Assert.Equal(2, new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(3, [(2, 0, 0), (2, 1, 1)])).Root);

    [Fact]
    public void Successors_HoldTheRightChildFirst()
    {
        var children = new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(3, [(2, 0, 0), (2, 1, 1)])).Successors(2);

        Assert.Equal([1, 0], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_ReadsTheLeftChildAtSlotZero() =>
        Assert.Equal(0, new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(3, [(2, 0, 0), (2, 1, 1)])).SlotsOf(2).ChildIn(0));
}
