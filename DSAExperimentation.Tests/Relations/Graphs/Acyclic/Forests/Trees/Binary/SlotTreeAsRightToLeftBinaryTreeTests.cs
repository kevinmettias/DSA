using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The binary-tree-general arm over linked nodes: a node's children view holds its right child first, and its
// slots are the node's own. The contract suite holds every read to the model, over linked nodes and the form.
public sealed partial class SlotTreeAsRightToLeftBinaryTreeTests
{
    [Fact]
    public void Successors_HoldTheRightChildFirst()
    {
        var (parent, left, right) = Family();
        var children = new SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>(default).Successors(parent);

        Assert.Equal([right, left], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_ReadsTheLeftChildAtSlotZero()
    {
        var (parent, left, _) = Family();

        Assert.Same(left, new SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>(default).SlotsOf(parent).ChildIn(0));
    }

    // A parent node holding a left and a right child.
    private static (BinaryTreeNode<int> Parent, BinaryTreeNode<int> Left, BinaryTreeNode<int> Right) Family()
    {
        var (left, right) = (new BinaryTreeNode<int>(1), new BinaryTreeNode<int>(2));

        return (new BinaryTreeNode<int>(0) { Left = left, Right = right }, left, right);
    }
}
