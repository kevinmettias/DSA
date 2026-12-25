using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The dedicated right-to-left binary tree's construction: arrays of different lengths, and arrays that are not a
// rooted tree, are refused, the root is the vertex no array names, and the tree keeps its own copy of the arrays,
// so a later write to the caller's cannot undo the shape it checked. The contract suite holds its reads.
public sealed partial class RightToLeftBinaryTreeTests
{
    [Fact]
    public void RightToLeftBinaryTree_ArraysOfDifferentLengths_AreRefused() =>
        Assert.Throws<ArgumentException>(() => new RightToLeftBinaryTree([-1, -1], [-1]));

    [Fact]
    public void RightToLeftBinaryTree_TwoRoots_AreRefused() =>
        Assert.Throws<ArgumentException>(() => new RightToLeftBinaryTree([-1, -1], [-1, -1]));

    [Fact]
    public void RightToLeftBinaryTree_AWriteToTheCallersArrays_IsNotSeen()
    {
        int[] left = [1, -1, -1];
        int[] right = [2, -1, -1];
        var tree = new RightToLeftBinaryTree(left, right);

        (left[0], right[0]) = (-1, -1);

        Assert.Equal((1, 2), (tree.SlotsOf(0).ChildIn(0), tree.SlotsOf(0).ChildIn(1)));
    }

    [Fact]
    public void Root_IsTheVertexNoArrayNames() => Assert.Equal(1, new RightToLeftBinaryTree([-1, 0], [-1, -1]).Root);

    [Fact]
    public void Successors_HoldTheRightChildFirst()
    {
        var children = new RightToLeftBinaryTree([1, -1, -1], [2, -1, -1]).Successors(0);

        Assert.Equal([2, 1], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_ReadsTheLeftChildAtSlotZero() => Assert.Equal(1, new RightToLeftBinaryTree([1, -1, -1], [2, -1, -1]).SlotsOf(0).ChildIn(0));
}
