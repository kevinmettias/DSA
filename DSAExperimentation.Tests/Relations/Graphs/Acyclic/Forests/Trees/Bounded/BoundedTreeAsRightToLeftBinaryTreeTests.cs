using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// The binary bounded tree configured right to left at one vertex; the contract suite holds it to the model.
public sealed partial class BoundedTreeAsRightToLeftBinaryTreeTests
{
    private static readonly BoundedTreeAsRightToLeftBinaryTree Tree = new(new BoundedTree<BinaryArity>([1, 2, -1, -1, -1, -1]));

    [Fact]
    public void Successors_HoldTheRightChildFirst()
    {
        var children = Tree.Successors(0);

        Assert.Equal([2, 1], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_ReadsTheLeftChildAtSlotZero() => Assert.Equal(1, Tree.SlotsOf(0).ChildIn(0));
}
