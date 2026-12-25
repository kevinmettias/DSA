using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Positional;

// A forest adds one condition to a DAG: no vertex is the child of two edges. A shared descendant, which the DAG
// allows, is what that refuses; several roots it still allows, because one root is the next step's condition. The
// parents it finds are the check, and it keeps them.
public sealed partial class PositionalForestTests
{
    [Fact]
    public void PositionalForest_ASharedDescendant_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Forested(4, [(0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0)]));

    [Fact]
    public void PositionalForest_TwoTrees_AreKept() => Assert.Equal(-1, Forested(4, [(0, 1, 0), (2, 3, 0)]).ParentOf(2));

    [Fact]
    public void ParentOf_IsTheVertexAnEdgeReachesItFrom() => Assert.Equal(0, Forested(2, [(0, 1, 0)]).ParentOf(1));

    [Fact]
    public void ParentOf_ARootOfTheForest_IsMinusOne() => Assert.Equal(-1, Forested(2, [(0, 1, 0)]).ParentOf(0));

    [Fact]
    public void VertexCount_IsTheGraphsOwn() => Assert.Equal(2, Forested(2, [(0, 1, 0)]).VertexCount);

    // The condition below it is the DAG's, not the forest's: a cycle cannot be offered to a forest at all.
    [Fact]
    public void PositionalForest_ACycle_CannotBeOfferedToIt() =>
        Assert.Throws<ArgumentException>(() => new PositionalDag(new PositionalGraph(2, [(0, 1, 0), (1, 0, 0)])));

    private static PositionalForest Forested(int vertexCount, (int From, int To, int Position)[] edges) =>
        new(new PositionalDag(new PositionalGraph(vertexCount, edges)));
}
