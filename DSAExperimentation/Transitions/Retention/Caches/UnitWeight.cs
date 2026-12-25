namespace DSAExperimentation.Transitions.Retention.Caches;

/// <summary>Weighs every entry one, so a capacity counts entries.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
public readonly struct UnitWeight<TKey, TValue> : IEntryWeight<TKey, TValue>
{
    /// <inheritdoc/>
    public long Of(TKey key, TValue value) => 1;
}
