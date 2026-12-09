using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The property-map experiment's loop (program S): each key looked up and set to one more than it held, the count
// it held kept in order - a frequency count, a lookup and a set per step, through the contract, generic in the map.
internal static class FrequencyRun
{
    public static int[] Of<TMap>(TMap counts, int[] keys)
        where TMap : IPropertyMap<int, int>
    {
        var seenBefore = new int[keys.Length];

        for (var index = 0; index < keys.Length; index++)
        {
            counts.TryGetValue(keys[index], out var count);
            seenBefore[index] = count;
            counts.Set(keys[index], count + 1);
        }

        return seenBefore;
    }
}
