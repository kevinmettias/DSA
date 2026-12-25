namespace DSAExperimentation.Transitions.Retention.Caches;

// A cache bounded by weight may have to give up several entries for one heavy newcomer. Most policies keep
// an order, so the victim after next is as right as the next; MRU's list keeps only its last place right
// between insertions, and names a wrong key when asked twice. That is a promise about the policy and not
// something a caller sees in its answers, so it is a type of its own that a cache can ask for.
/// <summary>An eviction policy that may be asked for several victims in a row, each the one its rule names next.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public interface IVictimSequence<TKey> : IEvictionPolicy<TKey>;
