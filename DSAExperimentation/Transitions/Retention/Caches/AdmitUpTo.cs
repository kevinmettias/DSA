namespace DSAExperimentation.Transitions.Retention.Caches;

// The threshold rule of web caches (Abrams and others, "Caching proxies", 1995): one large file would push
// out many small ones, each as likely to be asked for as it is, so files over a size are never kept.
/// <summary>Lets in entries up to a weight.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
/// <param name="heaviest">The most an entry may weigh.</param>
public readonly struct AdmitUpTo<TKey>(long heaviest) : IAdmissionPolicy<TKey>
{
    private readonly long _heaviest = heaviest;

    /// <inheritdoc/>
    public bool Admits(TKey key, long weight) => weight <= _heaviest;
}
