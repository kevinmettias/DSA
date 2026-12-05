namespace DSAExperimentation.Mechanisms.Cache;

// A minimal eviction policy for the policy-composed cache: the oldest insertion goes first, and a
// read or rewrite changes nothing. It is deliberately not a re-expression of the specialized caches -
// a FIFO policy is observable behavior LeetCode's LRU/LFU problems never ask for, which is what makes
// it a policy a caller can compose rather than another fast path.
//
// The queue can hold keys that already left by eviction; SelectVictim skips those, so no removal
// operation must exist on the policy contract for this shape to stay correct.
//
// A struct whose state lives in the queue and set it references, so a copy shares one history and
// PolicyCache can take it as a type argument. Build it with new(): the default value holds no queue.
/// <summary>An eviction policy that gives up the key inserted earliest, ignoring later uses.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public readonly struct FifoEvictionPolicy<TKey> : IEvictionPolicy<TKey>
    where TKey : notnull
{
    private readonly Queue<TKey> _insertionOrder = new();
    private readonly HashSet<TKey> _present = [];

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
        _insertionOrder.Enqueue(key);
        _present.Add(key);
    }

    /// <summary>Names the earliest inserted key still present, forgetting it.</summary>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim()
    {
        while (_insertionOrder.TryDequeue(out var key))
        {
            if (_present.Remove(key))
            {
                return key;
            }
        }

        throw new InvalidOperationException("The eviction policy holds no key to give up.");
    }
}
