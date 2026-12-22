namespace DSAExperimentation.Algorithms.Sequences.Sampling;

/// <summary>Deterministic seeded reservoir sampling (Algorithm R).</summary>
public static class ReservoirSampler
{
    /// <summary>Draws a uniform-seeded reservoir sample of at most size elements.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The stream items.</param>
    /// <param name="size">The reservoir capacity, positive.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The reservoir contents.</returns>
    public static T[] Sample<T>(IReadOnlyList<T> items, int size, int seed)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        var count = Math.Min(size, items.Count);
        var reservoir = new T[count];

        for (var index = 0; index < count; index++)
        {
            reservoir[index] = items[index];
        }

        var random = new Random(seed);

        for (var index = count; index < items.Count; index++)
        {
            var slot = random.Next(index + 1);

            if (slot < count)
            {
                reservoir[slot] = items[index];
            }
        }

        return reservoir;
    }
}
