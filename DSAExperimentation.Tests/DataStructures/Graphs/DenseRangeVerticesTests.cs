using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The dense range: one vertex per index, each its own index, and an index past the last refused.
public sealed partial class DenseRangeVerticesTests
{
    [Fact]
    public void Count_IsTheCountGiven() => Assert.Equal(4, new DenseRangeVertices(4).Count);

    [Fact]
    public void VertexAt_IsTheIndex() => Assert.Equal(3, new DenseRangeVertices(4).VertexAt(3));

    [Fact]
    public void VertexAt_AnIndexPastTheLast_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new DenseRangeVertices(4).VertexAt(4));

    [Fact]
    public void IndexOf_IsTheVertex() => Assert.Equal(2, new DenseRangeVertices(4).IndexOf(2));
}
