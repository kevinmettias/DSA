using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Positional;

// A binary tree adds one condition to a rooted tree: no vertex has three children. The tree with three is a
// usable rooted tree - it answers for its root and its parents - and only this step refuses it. The positions the
// two children sit at are not yet its business, so a lone child at position 7 passes here.
public sealed partial class PositionalBinaryTreeTests
{
    [Fact]
    public void PositionalBinaryTree_ThreeChildren_AreRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalBinaryTree(ThreeChildren()));

    [Fact]
    public void PositionalRootedTree_ThreeChildren_IsUsableBeforeTheLimitIsApplied()
    {
        var tree = ThreeChildren();

        Assert.Equal(0, tree.Root);
        Assert.Equal(0, tree.Forest.ParentOf(3));
    }

    [Fact]
    public void PositionalBinaryTree_TwoChildren_AreKept() => Assert.Equal(0, Limited(3, [(0, 1, 0), (0, 2, 1)]).Root);

    [Fact]
    public void PositionalBinaryTree_AChildAtPositionSeven_IsKept() => Assert.Equal(0, Limited(2, [(0, 1, 7)]).Root);

    private static PositionalRootedTree ThreeChildren() => RootedTree(4, [(0, 1, 0), (0, 2, 1), (0, 3, 2)]);

    private static PositionalBinaryTree Limited(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(RootedTree(vertexCount, edges));

    private static PositionalRootedTree RootedTree(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(new PositionalForest(new PositionalDag(new PositionalGraph(vertexCount, edges))));
}
