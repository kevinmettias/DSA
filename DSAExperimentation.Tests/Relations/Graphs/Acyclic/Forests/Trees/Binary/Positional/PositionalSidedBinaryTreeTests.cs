using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;

// Naming the sides adds one condition to a binary tree: every child sits at position 0 or 1. What it buys is the
// question a binary tree by arity cannot answer - which child is the left one - and either side may be empty.
public sealed partial class PositionalSidedBinaryTreeTests
{
    [Fact]
    public void PositionalSidedBinaryTree_AChildAtPositionSeven_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Sided(2, [(0, 1, 7)]));

    [Fact]
    public void LeftOf_IsTheChildAtPositionZero() => Assert.Equal(1, Sided(3, [(0, 1, 0), (0, 2, 1)]).LeftOf(0));

    [Fact]
    public void RightOf_IsTheChildAtPositionOne() => Assert.Equal(2, Sided(3, [(0, 1, 0), (0, 2, 1)]).RightOf(0));

    [Fact]
    public void LeftOf_AVertexWithOnlyARightChild_IsMinusOne() => Assert.Equal(-1, Sided(2, [(0, 1, 1)]).LeftOf(0));

    [Fact]
    public void RightOf_ALeaf_IsMinusOne() => Assert.Equal(-1, Sided(2, [(0, 1, 0)]).RightOf(1));

    private static PositionalSidedBinaryTree Sided(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(new PositionalBinaryTree(new PositionalRootedTree(new PositionalForest(new PositionalDag(new PositionalGraph(vertexCount, edges))))));
}
