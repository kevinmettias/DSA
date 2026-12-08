using DSAExperimentation.Algorithms.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.Trees;

// The right-to-left binary tree's consumer at its edges; the contract suite runs it over every implementation.
// A single vertex is its own right side and reverse in-order; a left-only chain is seen whole from the right;
// a search tree reads descending in reverse in-order.
public sealed partial class RightToLeftBinaryTreeViewsTests
{
    [Fact]
    public void RightSide_ALeftOnlyChain_IsTheWholeChain()
    {
        var chain = new RightToLeftBinaryTree([1, 2, -1], [-1, -1, -1]);

        var side = RightToLeftBinaryTreeViews.RightSide<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(chain, 0);

        Assert.Equal([0, 1, 2], side);
    }

    [Fact]
    public void ReverseInOrder_ASearchTreeOverItsVertexNumbers_ReadsDescending()
    {
        // 3 at the root, 1 and 5 below it, 0, 2, 4 and 6 at the leaves: in-order 0 to 6.
        var tree = new RightToLeftBinaryTree([-1, 0, -1, 1, -1, 4, -1], [-1, 2, -1, 5, -1, 6, -1]);

        var order = RightToLeftBinaryTreeViews.ReverseInOrder<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(tree, 3);

        Assert.Equal([6, 5, 4, 3, 2, 1, 0], order);
    }

    [Fact]
    public void RightSide_ASingleVertex_IsThatVertex()
    {
        var single = new RightToLeftBinaryTree([-1], [-1]);

        var side = RightToLeftBinaryTreeViews.RightSide<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(single, 0);

        Assert.Equal([0], side);
    }
}
