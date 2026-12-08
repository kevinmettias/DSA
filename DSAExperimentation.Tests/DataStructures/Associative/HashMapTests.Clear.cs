using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// HashMap.Clear (program S, R5), which the property-map contract asks of every map: every key goes, and
// the map takes keys again afterwards, reusing its arrays.
public sealed partial class HashMapTests
{
    private const int ClearedKeys = 40;

    [Fact]
    public void Clear_EmptiesTheMap()
    {
        var map = Filled();

        map.Clear();

        Assert.Equal(0, map.Count);
        Assert.All(Enumerable.Range(0, ClearedKeys), key => Assert.False(map.HasKey(key)));
    }

    [Fact]
    public void Clear_LeavesTheMapUsable()
    {
        var map = Filled();
        map.Clear();

        map.Set(ClearedKeys, ClearedKeys);

        Assert.True(map.TryGetValue(ClearedKeys, out var value));
        Assert.Equal(ClearedKeys, value);
        Assert.Equal(1, map.Count);
    }

    private static HashMap<int, int> Filled()
    {
        var map = new HashMap<int, int>();

        for (var key = 0; key < ClearedKeys; key++)
        {
            map.Set(key, key);
        }

        return map;
    }
}
