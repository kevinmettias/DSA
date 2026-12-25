using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Positional;

// A rooted tree adds one condition to a forest: exactly one vertex has no parent. Two trees are refused, and so
// is no vertex at all, which has no root to be the one. Nothing walks the edges to see that the root reaches
// every vertex: with one parent each and no cycle below, every walk up the parents ends at the one root.
public sealed partial class PositionalRootedTreeTests
{
    [Fact]
    public void Root_IsTheVertexNoEdgeReaches() => Assert.Equal(2, Rooted(3, [(2, 0, 0), (2, 1, 1)]).Root);

    [Fact]
    public void PositionalRootedTree_TwoRoots_AreRefused() => Assert.Throws<ArgumentException>(() => Rooted(4, [(0, 1, 0), (2, 3, 0)]));

    [Fact]
    public void PositionalRootedTree_NoVertices_AreRefused() => Assert.Throws<ArgumentException>(() => Rooted(0, []));

    [Fact]
    public void PositionalRootedTree_AChainOfEveryVertex_IsKept() => Assert.Equal(0, Rooted(3, [(0, 1, 0), (1, 2, 0)]).Root);

    [Fact]
    public void Dag_IsTheOneBelowTheForest() => Assert.Equal(3, Rooted(3, [(0, 1, 0), (1, 2, 0)]).Dag.Graph.VertexCount);

    private static PositionalRootedTree Rooted(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(new PositionalForest(new PositionalDag(new PositionalGraph(vertexCount, edges))));
}
