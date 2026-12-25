using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees;

// The tree-shape check every right-to-left binary tree arm makes: the root of a rooted tree, and a refusal of an
// edge leaving the vertices, a vertex with two parents, two roots, and a cycle the root does not reach. Its
// acyclic form, which the DAG-derived arm uses, makes every refusal but the last: a cycle it is told is absent
// goes unrefused, the trust its caller's DAG earned.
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

    [Fact]
    public void RootOfAcyclic_ARootedTree_IsTheVertexNoEdgeReaches() => Assert.Equal(2, TreeShapeCheck.RootOfAcyclic(3, [(2, 0), (2, 1)]));

    [Fact]
    public void RootOfAcyclic_AVertexWithTwoParents_IsRefused() =>
        Assert.Throws<ArgumentException>(() => TreeShapeCheck.RootOfAcyclic(3, [(0, 2), (1, 2), (0, 1)]));

    [Fact]
    public void RootOfAcyclic_TwoRoots_AreRefused() => Assert.Throws<ArgumentException>(() => TreeShapeCheck.RootOfAcyclic(2, []));

    [Fact]
    public void RootOfAcyclic_ACycleItIsToldIsAbsent_IsNotWalked() => Assert.Equal(0, TreeShapeCheck.RootOfAcyclic(3, [(1, 2), (2, 1)]));
}
