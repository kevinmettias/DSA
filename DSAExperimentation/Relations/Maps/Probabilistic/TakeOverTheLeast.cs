namespace DSAExperimentation.Relations.Maps.Probabilistic;

// The space-saving algorithm (Metwally, Agrawal and El Abbadi). The counts always add up to the number of uses, so with m
// counters the least is at most n / m after n uses, and no estimate is further than that above the truth.
/// <summary>Gives the least counter to the new item, which counts on from there. Estimates of counted items are never too low.</summary>
public readonly struct TakeOverTheLeast : IFullCounters
{
    /// <inheritdoc/>
    public static void Admit<TItem>(Dictionary<TItem, long> counters, TItem item)
        where TItem : notnull
    {
        ArgumentNullException.ThrowIfNull(counters);
        var least = counters.MinBy(counter => counter.Value);

        counters.Remove(least.Key);
        counters[item] = least.Value + 1;
    }
}
