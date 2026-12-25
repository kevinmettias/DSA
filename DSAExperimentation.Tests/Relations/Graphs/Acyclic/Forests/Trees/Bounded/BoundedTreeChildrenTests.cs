using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A bounded-tree vertex's children in position order, empty positions skipped, and an index past them refused.
public sealed partial class BoundedTreeChildrenTests
{
    private static readonly BoundedTree<BoundedTreeTests.TernaryArity> Tree = new([-1, 1, 2, -1, -1, -1, -1, -1, -1]);

    [Fact]
    public void Count_SkipsEmptyPositions() => Assert.Equal(2, new BoundedTreeChildren<BoundedTreeTests.TernaryArity>(Tree, 0).Count);

    [Fact]
    public void Get_ReadsTheChildrenInPositionOrder()
    {
        var children = new BoundedTreeChildren<BoundedTreeTests.TernaryArity>(Tree, 0);

        Assert.Equal([1, 2], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Get_AnIndexPastTheChildren_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedTreeChildren<BoundedTreeTests.TernaryArity>(Tree, 0).Get(2));
}
