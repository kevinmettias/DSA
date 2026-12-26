namespace DSAExperimentation.Relations.Maps.Probabilistic;

/// <summary>What a summary of the most frequent items does with a new item when all its counters are taken.</summary>
public interface IFullCounters
{
    /// <summary>Deals with an item that has no counter when none is free.</summary>
    /// <typeparam name="TItem">The item type.</typeparam>
    /// <param name="counters">The items that have a counter, with their counts. Afterwards there are no more of them.</param>
    /// <param name="item">The item, which is not among them.</param>
    static abstract void Admit<TItem>(Dictionary<TItem, long> counters, TItem item)
        where TItem : notnull;
}
