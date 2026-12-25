namespace DSAExperimentation.Transitions.Retention.Caches;

/// <summary>Says how much of a cache's capacity an entry takes: one each, its bytes, its cost to keep.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
public interface IEntryWeight<TKey, TValue>
{
    /// <summary>Weighs an entry; the same entry always weighs the same.</summary>
    /// <param name="key">The entry's key.</param>
    /// <param name="value">Its value.</param>
    /// <returns>The weight, 0 or more.</returns>
    long Of(TKey key, TValue value);
}
