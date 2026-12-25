using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// The bounded tree (program S) at an arity of three, the dimension a caller's own witness opens: a child is read
// by vertex and position, the root is the vertex no position names, and positions whose length is not a
// multiple of the degree, or that give a vertex two parents, are refused; the tree keeps its own copy of the
// positions, so a later write to the caller's cannot undo the shape it checked.
public sealed partial class BoundedTreeTests
{
    // Vertex 0 holds 1 at position 0 and 2 at position 2; vertices 1 and 2 hold nothing.
    private static readonly int[] Positions = [1, -1, 2, -1, -1, -1, -1, -1, -1];

    [Fact]
    public void ChildAt_ReadsTheChildAtAPosition()
    {
        var tree = new BoundedTree<TernaryArity>(Positions);

        Assert.Equal((1, -1, 2), (tree.ChildAt(0, 0), tree.ChildAt(0, 1), tree.ChildAt(0, 2)));
    }

    [Fact]
    public void BoundedTree_AWriteToTheCallersPositions_IsNotSeen()
    {
        int[] positions = [.. Positions];
        var tree = new BoundedTree<TernaryArity>(positions);

        positions[0] = -1;

        Assert.Equal(1, tree.ChildAt(0, 0));
    }

    [Fact]
    public void Count_IsThePositionsOverTheDegree() => Assert.Equal(3, new BoundedTree<TernaryArity>(Positions).Count);

    [Fact]
    public void Root_IsTheVertexNoPositionNames() => Assert.Equal(0, new BoundedTree<TernaryArity>(Positions).Root);

    [Fact]
    public void BoundedTree_PositionsNotAMultipleOfTheDegree_AreRefused() =>
        Assert.Throws<ArgumentException>(() => new BoundedTree<TernaryArity>([1, -1]));

    [Fact]
    public void BoundedTree_AVertexWithTwoParents_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new BoundedTree<TernaryArity>([2, -1, -1, 2, -1, -1, -1, -1, -1]));

    // Three child positions per vertex, the test's own arity.
    internal readonly struct TernaryArity : IArity
    {
        public static int Degree => 3;
    }
}
