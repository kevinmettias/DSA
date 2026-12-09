using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Properties;

// The property-map laws (IPropertyMap; program S), held by every implementation - the hash map, the sorted array,
// the association list and the vertex maps - over a seeded script of sets, lookups and an occasional clear
// checked against a dictionary: a key set holds the value last set for it, a key never set (or cleared) holds
// none, even when another key holds the value type's default.
public abstract class PropertyMapContractTests<TMap>
    where TMap : IPropertyMap<int, int>
{
    private const int Keys = 24;
    private const int Steps = 600;
    private const int Seed = 2026;
    private const int ClearOneIn = 50;

    [Fact]
    public void Script_OfSetsLookupsAndClears_AgreesWithADictionary()
    {
        var map = Create();
        var model = new Dictionary<int, int>();
        var random = new Random(Seed);

        for (var step = 0; step < Steps; step++)
        {
            Apply(random, ref map, model);
        }
    }

    [Fact]
    public void TryGetValue_AKeyNeverSet_HoldsNoneBesideADefaultValue()
    {
        var map = Create();
        map.Set(1, 0);

        Assert.False(map.TryGetValue(2, out _));
    }

    // The implementation under test, empty, able to hold the keys 0 to Keys - 1.
    protected abstract TMap Create();

    private static void Apply(Random random, ref TMap map, Dictionary<int, int> model)
    {
        var key = random.Next(Keys);

        if (random.Next(ClearOneIn) == 0)
        {
            map.Clear();
            model.Clear();
            return;
        }

        if (random.Next(2) == 0)
        {
            var value = random.Next(3);
            map.Set(key, value);
            model[key] = value;
            return;
        }

        Assert.Equal(model.TryGetValue(key, out var expected), map.TryGetValue(key, out var actual));
        Assert.Equal(expected, actual);
    }
}
