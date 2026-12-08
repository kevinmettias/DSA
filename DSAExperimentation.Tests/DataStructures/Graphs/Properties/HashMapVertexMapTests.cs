using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Properties;

// The library's hash map as a vertex map (program S, R5) at its edges; the property-map contract suite holds
// it to a dictionary model beside the Dictionary-backed, dense and stamped maps. A map built over an
// existing hash map reads and writes that map, with that map's equality; copies share it; Clear empties it.
public sealed partial class HashMapVertexMapTests
{
    private const string Vertex = "Vertex";
    private const int Value = 7;

    [Fact]
    public void Set_OverAnExistingMap_WritesThroughToIt()
    {
        var backing = new HashMap<string, int>();
        var map = new HashMapVertexMap<string, int>(backing);

        map.Set(Vertex, Value);

        Assert.True(backing.TryGetValue(Vertex, out var stored));
        Assert.Equal(Value, stored);
    }

    [Fact]
    public void TryGetValue_UsesTheBackingMapsEquality()
    {
        var map = new HashMapVertexMap<string, int>(new HashMap<string, int>(StringComparer.OrdinalIgnoreCase));
        map.Set(Vertex, Value);

        var found = map.TryGetValue(Vertex.ToUpperInvariant(), out var value);

        Assert.True(found);
        Assert.Equal(Value, value);
    }

    [Fact]
    public void Clear_EmptiesTheMapForEveryCopy()
    {
        var map = new HashMapVertexMap<string, int>();
        var copy = map;
        map.Set(Vertex, Value);

        copy.Clear();

        Assert.False(map.TryGetValue(Vertex, out _));
    }
}
