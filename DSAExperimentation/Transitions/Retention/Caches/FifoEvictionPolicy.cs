namespace DSAExperimentation.Transitions.Retention.Caches;

// A minimal eviction policy for the policy-composed cache: the oldest insertion goes first, and a
// read or rewrite changes nothing. It is deliberately not a re-expression of the specialized caches -
// a FIFO policy is observable behavior LeetCode's LRU/LFU problems never ask for, which is what makes
// it a policy a caller can compose rather than another fast path.
//
// Removal is lazy: OnRemove only forgets the key, and SelectVictim skips queue entries that are no
// longer current. Each insertion is stamped, and an entry is current only while its stamp is the key's
// latest, so a key removed and inserted again leaves its old entry behind as stale rather than letting
// it jump the queue ahead of keys inserted between the two.
//
// A struct whose state lives in the ledger it references, so a copy shares one history and
// PolicyCache can take it as a type argument. Build it with new(): the default value holds no ledger.
/// <summary>An eviction policy that gives up the key inserted earliest, ignoring later uses.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public readonly struct FifoEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private readonly Ledger _ledger = new();

    /// <summary>Creates a policy with no key recorded.</summary>
    public FifoEvictionPolicy()
    {
    }

    /// <summary>Records an access, which FIFO ignores: insertion order alone decides.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
    }

    /// <summary>Records a new key behind every key already inserted.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key)
    {
        var stamp = _ledger.NextStamp++;
        _ledger.InsertionOrder.Enqueue((key, stamp));
        _ledger.CurrentStamp[key] = stamp;
    }

    /// <summary>Forgets a key the cache removed; its queue entry becomes stale.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key) => _ledger.CurrentStamp.Remove(key);

    /// <summary>Names the earliest inserted key still present, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        while (_ledger.InsertionOrder.TryDequeue(out var entry))
        {
            if (_ledger.CurrentStamp.TryGetValue(entry.Key, out var stamp) && stamp == entry.Stamp)
            {
                _ledger.CurrentStamp.Remove(entry.Key);
                return entry.Key;
            }
        }

        throw new InvalidOperationException(CacheConstants.NoVictimMessage);
    }

    private sealed class Ledger
    {
        public Queue<(TKey Key, long Stamp)> InsertionOrder { get; } = new();

        public Dictionary<TKey, long> CurrentStamp { get; } = [];

        public long NextStamp { get; set; }
    }
}
