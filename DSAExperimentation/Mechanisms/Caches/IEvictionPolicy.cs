namespace DSAExperimentation.Mechanisms.Caches;

// The review's mechanisms discussion (the architecture review of 2026-12-04, its Mechanisms family)
// keeps eviction policies apart from cache implementations: a policy is told about a key's access and
// insertion and names the entry to give up when room is needed, while the cache owns the storage and
// the capacity invariant. The specialized linked LRU and bucketed LFU stay beside this composed form
// - they are the measured fast paths, not expressions of this interface - which the review states
// explicitly: "never reduced to comparators over one priority queue".
//
// A policy accumulates history (an order, counts), so it is a value whose state lives behind the
// references it holds, and PolicyCache takes it as a struct type argument: each call is a constrained
// call the JIT can inline - compile-time policy composition, not a virtual call through an interface
// field (the review's mechanisms discussion favours the former where performance matters).
//
// The lifecycle law that keeps policy and contents in step: the keys a policy knows are exactly the keys
// the cache holds. OnInsert adds a key, and SelectVictim and OnRemove forget one - SelectVictim the key
// it names, OnRemove a key the cache's caller removed. PolicyCache only asks for a victim when it is
// full and always inserts the new key straight after, which a policy may rely on (MRU's O(1) end-swap
// does). PolicyCacheLifecycleTests holds every shipped policy to the law under random sets, reads and
// removals.
/// <summary>Chooses which cached key to give up when a fixed-capacity cache must make room.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public interface IEvictionPolicy<TKey>
{
    /// <summary>Records that a key was read or rewritten, a use of that entry.</summary>
    /// <param name="key">The key that was used.</param>
    void OnAccess(TKey key);

    /// <summary>Records that a key entered the cache for the first time.</summary>
    /// <param name="key">The key that was inserted.</param>
    void OnInsert(TKey key);

    /// <summary>Records that the cache's caller removed a key, so the policy never names it until it is inserted again.</summary>
    /// <param name="key">The key that was removed.</param>
    void OnRemove(TKey key);

    /// <summary>Names the key to evict, forgetting it so the next choice starts from the remaining entries.</summary>
    /// <returns>The key whose entry makes room for a new one.</returns>
    TKey SelectVictim();
}
