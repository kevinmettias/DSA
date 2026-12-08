using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// The arity check the two positional configurations share: each edge as a parent and its child, and an edge at a
// position other than 0 or 1 refused, naming the parameter the caller gave.
public sealed partial class PositionalBinaryEdgesTests
{
    [Fact]
    public void Of_EdgesAtPositionsZeroAndOne_AreTheirParentsAndChildren() =>
        Assert.Equal([(0, 1), (0, 2)], PositionalBinaryEdges.Of(new PositionalGraph(3, [(0, 2, 1), (0, 1, 0)]), "graph"));

    [Fact]
    public void Of_AnEdgeAtPositionTwo_IsRefusedNamingTheParameter() =>
        Assert.Equal("dag", Assert.Throws<ArgumentException>(() => PositionalBinaryEdges.Of(new PositionalGraph(2, [(0, 1, 2)]), "dag")).ParamName);
}
