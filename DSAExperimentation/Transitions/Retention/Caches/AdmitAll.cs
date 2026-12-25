namespace DSAExperimentation.Transitions.Retention.Caches;

/// <summary>Lets every entry in, as a cache with no admission rule does.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public readonly struct AdmitAll<TKey> : IAdmissionPolicy<TKey>
{
    /// <inheritdoc/>
    public bool Admits(TKey key, long weight) => true;
}
