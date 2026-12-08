using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Properties;

// The open-addressing vertex map (program S, R5) at its edges; the property-map contract suite holds it to a
// dictionary model beside the chained, Dictionary-backed, dense and stamped maps. Its identity is the type's:
// under reference identity two equal but distinct strings are two vertices. Copies share the table.
public sealed partial class ProbingVertexMapTests
{
    private const int Value = 5;

    [Fact]
    public void Set_UnderReferenceIdentity_KeepsEqualButDistinctVerticesApart()
    {
        var map = new ProbingVertexMap<string, int, ReferenceIdentity<string>>();
        var first = new string('v', 3);
        var second = new string('v', 3);

        map.Set(first, Value);

        Assert.True(map.TryGetValue(first, out _));
        Assert.False(map.TryGetValue(second, out _));
    }

    [Fact]
    public void TryGetValue_ReadsWhatACopySet()
    {
        var map = new ProbingVertexMap<int, int, StructuralIdentity<int>>();
        var copy = map;
        copy.Set(Value, Value);

        var found = map.TryGetValue(Value, out var value);

        Assert.True(found);
        Assert.Equal(Value, value);
    }

    [Fact]
    public void Clear_EmptiesTheMapForEveryCopy()
    {
        var map = new ProbingVertexMap<int, int, StructuralIdentity<int>>();
        var copy = map;
        map.Set(Value, Value);

        copy.Clear();

        Assert.False(map.TryGetValue(Value, out _));
    }
}
