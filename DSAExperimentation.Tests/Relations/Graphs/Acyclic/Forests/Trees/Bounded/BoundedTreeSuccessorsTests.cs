using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;
using Ternary = DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded.BoundedTreeTests.TernaryArity;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// The bounded tree's order is open: the natural order follows positions, the reverse runs from the last
// position to the first, over a ternary vertex.
public sealed partial class BoundedTreeSuccessorsTests
{
    private static readonly BoundedTree<Ternary> Tree = new([1, 2, 3, -1, -1, -1, -1, -1, -1, -1, -1, -1]);

    [Fact]
    public void Successors_UnderTheNaturalOrder_FollowPositions()
    {
        var children = new BoundedTreeSuccessors<Ternary, NaturalChildOrder<int, BoundedTreeChildren<Ternary>>, BoundedTreeChildren<Ternary>>(Tree).Successors(0);

        Assert.Equal([1, 2, 3], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_UnderTheReverseOrder_RunBackwards()
    {
        var children = new BoundedTreeSuccessors<Ternary, ReverseChildOrder<int, BoundedTreeChildren<Ternary>>, ReversedChildren<int, BoundedTreeChildren<Ternary>>>(Tree).Successors(0);

        Assert.Equal([3, 2, 1], Enumerable.Range(0, children.Count).Select(children.Get));
    }
}
