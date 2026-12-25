namespace DSAExperimentation.Transitions.Retention.Caches;

// Eviction says which entry leaves; admission, whether a new one is worth letting in, since most of what a
// long scan or a crawler asks for is never asked for again and only pushes out what is. The two are
// chosen apart: any admission composes with any eviction.
/// <summary>Decides whether an entry a cache does not hold may enter it.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public interface IAdmissionPolicy<TKey>
{
    /// <summary>Decides on one offer, which the policy may remember.</summary>
    /// <param name="key">The key offered, which the cache does not hold.</param>
    /// <param name="weight">What the entry would take of the cache's capacity.</param>
    /// <returns>Whether it may enter.</returns>
    bool Admits(TKey key, long weight);
}
