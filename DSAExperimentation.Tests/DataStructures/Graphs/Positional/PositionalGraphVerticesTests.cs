using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// A positional graph's vertices as a dense universe: one per vertex, each at its own index, and an index past the
// last refused.
public sealed partial class PositionalGraphVerticesTests
{
    private static readonly PositionalGraph Graph = new(3, [(0, 1, 0)]);

    [Fact]
    public void Count_IsTheVertexCount() => Assert.Equal(3, new PositionalGraphVertices(Graph).Count);

    [Fact]
    public void VertexAt_IsTheIndex() => Assert.Equal(2, new PositionalGraphVertices(Graph).VertexAt(2));

    [Fact]
    public void VertexAt_AnIndexPastTheLast_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PositionalGraphVertices(Graph).VertexAt(3));

    [Fact]
    public void IndexOf_IsTheVertex() => Assert.Equal(1, new PositionalGraphVertices(Graph).IndexOf(1));
}
