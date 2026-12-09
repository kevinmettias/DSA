using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.Algorithms.Associative;

// The consumer the property-map contract is written for (program S): a reading that uses what IPropertyMap
// promises and nothing more, run unchanged over the hash map, the BCL dictionary, open addressing, direct
// addressing, the sorted array and the association list. The pair summing to a target (LC 1) keeps each value's
// index as it passes and asks, for each value, whether its complement was seen.
/// <summary>Readings of a map that rely on the property-map contract alone.</summary>
public static class MapReadings
{
    /// <summary>The first pair of positions whose values sum to the target, the later found first, or (-1, -1).</summary>
    /// <typeparam name="TMap">The map, which records each value's last position.</typeparam>
    /// <param name="seen">The map, empty.</param>
    /// <param name="values">The values.</param>
    /// <param name="target">The sum sought.</param>
    /// <returns>The earlier and the later position, or (-1, -1) when no pair sums to the target.</returns>
    public static (int Earlier, int Later) PairSummingTo<TMap>(TMap seen, IReadOnlyList<int> values, int target)
        where TMap : IPropertyMap<int, int>
    {
        ArgumentNullException.ThrowIfNull(values);

        for (var index = 0; index < values.Count; index++)
        {
            if (seen.TryGetValue(target - values[index], out var earlier))
            {
                return (earlier, index);
            }

            seen.Set(values[index], index);
        }

        return (-1, -1);
    }
}
