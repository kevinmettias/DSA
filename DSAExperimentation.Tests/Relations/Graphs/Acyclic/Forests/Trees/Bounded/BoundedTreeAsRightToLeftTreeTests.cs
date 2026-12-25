using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A right-to-left tree need not be binary: a ternary bounded tree configured right to left enumerates a vertex's
// children from its last occupied position to its first, an empty position skipped.
public sealed partial class BoundedTreeAsRightToLeftTreeTests
{
    // Vertex 0 holds 1 at position 0, nothing at position 1 and 2 at position 2; vertex 2 holds 3 at position 1.
    private static readonly int[] Positions = [1, -1, 2, -1, -1, -1, -1, 3, -1, -1, -1, -1];

    [Fact]
    public void Successors_RunFromTheLastOccupiedPositionToTheFirst()
    {
        var children = new BoundedTreeAsRightToLeftTree<BoundedTreeTests.TernaryArity>(new(Positions)).Successors(0);

        Assert.Equal([2, 1], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_ALoneMiddleChild_IsTheOnlyChild()
    {
        var children = new BoundedTreeAsRightToLeftTree<BoundedTreeTests.TernaryArity>(new(Positions)).Successors(2);

        Assert.Equal([3], Enumerable.Range(0, children.Count).Select(children.Get));
    }
}
