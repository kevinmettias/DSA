using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees;

// The tree-shape check every right-to-left binary tree arm makes: the root of a rooted tree, and a refusal of an
// edge leaving the vertices, a vertex with two parents, two roots, and a cycle the root does not reach.
public sealed partial class TreeShapeCheckTests
{
    [Fact]
    public void RootOf_ARootedTree_IsTheVertexNoEdgeReaches() => Assert.Equal(2, TreeShapeCheck.RootOf(3, [(2, 0), (2, 1)]));

    [Fact]
    public void RootOf_AnEdgeLeavingTheVertices_IsRefused() => Assert.Throws<ArgumentException>(() => TreeShapeCheck.RootOf(2, [(0, 2)]));

    [Fact]
    public void RootOf_AVertexWithTwoParents_IsRefused() => Assert.Throws<ArgumentException>(() => TreeShapeCheck.RootOf(3, [(0, 2), (1, 2), (0, 1)]));

    [Fact]
    public void RootOf_TwoRoots_AreRefused() => Assert.Throws<ArgumentException>(() => TreeShapeCheck.RootOf(2, []));

    [Fact]
    public void RootOf_ACycleTheRootDoesNotReach_IsRefused() => Assert.Throws<ArgumentException>(() => TreeShapeCheck.RootOf(3, [(1, 2), (2, 1)]));
}
