namespace DSAExperimentation.Relations.Maps.Probabilistic;

/// <summary>Finds the items that make up most of a stream with a fixed number of counters.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
/// <typeparam name="TWhenFull">
/// What happens to a new item when no counter is free: <see cref="CountAllDown"/> for the Misra-Gries summary,
/// <see cref="TakeOverTheLeast"/> for space-saving.
/// </typeparam>
public sealed class HeavyHitters<TItem, TWhenFull> : IFrequencySketch<TItem>
    where TItem : notnull
    where TWhenFull : struct, IFullCounters
{
    private readonly Dictionary<TItem, long> _counters = [];
    private readonly int _most;

    /// <summary>Builds a summary that has seen nothing.</summary>
    /// <param name="counters">
    /// The number of counters m, at least 1. Every item that makes up more than one use in m + 1 has one at the end.
    /// </param>
    public HeavyHitters(int counters)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(counters);
        _most = counters;
    }

    /// <summary>The items that have a counter, among them all the frequent ones.</summary>
    public IReadOnlyCollection<TItem> Candidates => _counters.Keys;

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        if (_counters.TryGetValue(item, out var count) || _counters.Count < _most)
        {
            _counters[item] = count + 1;
        }
        else
        {
            TWhenFull.Admit(_counters, item);
        }
    }

    /// <summary>Estimates how often an item was added.</summary>
    /// <param name="item">The item.</param>
    /// <returns>Its counter, or 0 when it has none.</returns>
    public long Estimate(TItem item) => _counters.GetValueOrDefault(item);
}
