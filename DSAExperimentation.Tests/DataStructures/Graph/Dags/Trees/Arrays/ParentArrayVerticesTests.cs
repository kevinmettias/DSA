using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees.Arrays;

// The ids a parent array indexes, held to the bijection: one vertex per entry, and an id is its own
// index.
public sealed partial class ParentArrayVerticesTests
{
    private static readonly int[] Parent = [-1, 0, 0, 1, 1];

    [Fact]
    public void Count_IsTheEntriesTheArrayHolds() =>
        Assert.Equal(Parent.Length, new ParentArrayVertices(Parent).Count);

    [Fact]
    public void VertexAt_IsTheIdItself()
    {
        var vertices = new ParentArrayVertices(Parent);

        Assert.All(
            Enumerable.Range(0, Parent.Length),
            id => Assert.Equal(id, vertices.VertexAt(id)));
    }

    [Fact]
    public void IndexOf_IsTheIdItself()
    {
        var vertices = new ParentArrayVertices(Parent);

        Assert.All(
            Enumerable.Range(0, Parent.Length),
            id => Assert.Equal(id, vertices.IndexOf(id)));
    }

    [Fact]
    public void VertexAt_PastTheLastId_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new ParentArrayVertices(Parent).VertexAt(Parent.Length));
}
