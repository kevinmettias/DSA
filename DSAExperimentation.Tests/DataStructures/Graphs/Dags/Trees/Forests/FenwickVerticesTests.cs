using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// The 1-based positions of a Fenwick array, held to the bijection: position p is index p - 1, and the
// 0 the query loop stops at is not a vertex.
public sealed partial class FenwickVerticesTests
{
    private const int Size = 10;

    [Fact]
    public void Count_IsThePositionsTheArrayCovers() =>
        Assert.Equal(Size, new FenwickVertices(Size).Count);

    [Fact]
    public void VertexAt_IsThePositionOfAnIndex()
    {
        var vertices = new FenwickVertices(Size);

        Assert.All(
            Enumerable.Range(0, Size),
            index => Assert.Equal(index + 1, vertices.VertexAt(index)));
    }

    [Fact]
    public void IndexOf_IsTheIndexOfAPosition()
    {
        var vertices = new FenwickVertices(Size);

        Assert.All(
            Enumerable.Range(1, Size),
            position => Assert.Equal(position - 1, vertices.IndexOf(position)));
    }

    [Fact]
    public void IndexOf_TheZeroTheQueryLoopStopsAt_IsNotAVertex() =>
        Assert.Equal(-1, new FenwickVertices(Size).IndexOf(0));

    [Fact]
    public void VertexAt_PastTheLastPosition_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FenwickVertices(Size).VertexAt(Size));
}
