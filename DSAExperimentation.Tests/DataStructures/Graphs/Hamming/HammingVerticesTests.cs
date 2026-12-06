using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

// The dense-universe laws over a representation's strings: an index names one ranked value, the
// indices reach every value exactly once, IndexOf inverts VertexAt, and a value the representation
// does not rank is no vertex.
public sealed partial class HammingVerticesTests
{
    [Fact]
    public void Count_IsTheRepresentationsRanks()
        => Assert.Equal(2, new HammingVertices(HammingValues.Build(["ab", "cd"])).Count);

    [Fact]
    public void VertexAt_IsTheRanksOwnValue()
    {
        var vertices = new HammingVertices(HammingValues.Build(["ab", "cd", "ef"]));

        Assert.Equal(["ab", "cd", "ef"], Enumerable.Range(0, vertices.Count).Select(vertices.VertexAt));
    }

    [Fact]
    public void IndexOf_InvertsVertexAtInBothDirections()
    {
        var vertices = new HammingVertices(HammingValues.Build(["ab", "cd", "ef"]));

        for (var index = 0; index < vertices.Count; index++)
        {
            Assert.Equal(index, vertices.IndexOf(vertices.VertexAt(index)));
        }
    }

    [Fact]
    public void IndexOf_AValueOutsideTheRepresentation_IsNotAVertex()
        => Assert.Equal(-1, new HammingVertices(HammingValues.Build(["ab"])).IndexOf("zz"));
}
