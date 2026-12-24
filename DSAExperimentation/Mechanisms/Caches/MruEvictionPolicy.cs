using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// The review's eviction axis (the architecture review of 2026-12-04, its Mechanisms family) lists LRU,
// LFU, FIFO, random and MRU; the specialized LruCache and LfuCache are the two fast paths, and
// PolicyCache composes the others. FIFO gives up the oldest insertion and ignores uses, so MRU is its
// exact complement: the key used most recently goes first, and a rewrite is a use. It is the rule a
// cache asks for when the most recent entry is the one least likely to be wanted again - a scan that
// streams keys past a small capacity - which neither fast path can express.
//
// The recency list keeps one invariant: its last key is the most recently used. A use swaps the key to
// the end and a victim is the end itself - both O(1). The rest of the list is in no particular order,
// which suffices because PolicyCache inserts straight after every eviction, putting a new most-recent
// key at the end before the next victim is asked for; a removal swap-removes, and the cache is then
// below capacity, so an insert again precedes the next eviction. The policy keeps its own index because the
// cache tells it about insertions and uses but never about the eviction it asks for; SelectVictim
// forgets the key it names, as the contract requires.
//
// A struct whose state lives in the list and map it references, so a copy shares one history and
// PolicyCache can take it as a type argument. Build it with new(): the default value holds no list.
// value-sharing: allow -- a policy's history lives behind the list and map it references so that
// PolicyCache can take the policy as a struct type argument and a copy is meant to share one history,
// the same shape FifoEvictionPolicy and RandomEvictionPolicy take.
/// <summary>An eviction policy that gives up the key used most recently, a rewrite counting as a use.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public readonly struct MruEvictionPolicy<TKey> : IEvictionPolicy<TKey>
    where TKey : notnull
{
    // Keys in use order, oldest first; the last entry is the most recently used.
    private readonly List<TKey> _recency = [];
    private readonly HashMap<TKey, int> _indexByKey = new();

    /// <summary>Creates a policy with no key recorded.</summary>
    public MruEvictionPolicy()
    {
    }

    /// <summary>Records a use, moving the key to the most recent position.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
        if (!_indexByKey.TryGetValue(key, out var index))
        {
            return;
        }

        var last = _recency.Count - 1;

        if (index == last)
        {
            return;
        }

        var displaced = _recency[last];
        _recency[index] = displaced;
        _indexByKey.Set(displaced, index);
        _recency[last] = key;
        _indexByKey.Set(key, last);
    }

    /// <summary>Records a new key as the most recently used.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key)
    {
        _indexByKey.Set(key, _recency.Count);
        _recency.Add(key);
    }

    /// <summary>Forgets a key the cache removed, keeping the recency list dense.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key)
    {
        if (!_indexByKey.TryGetValue(key, out var index))
        {
            return;
        }

        var last = _recency.Count - 1;
        var displaced = _recency[last];
        _recency[index] = displaced;
        _indexByKey.Set(displaced, index);
        _recency.RemoveAt(last);
        _indexByKey.TryRemove(key);
    }

    /// <summary>Names the most recently used key, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_recency.Count == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var last = _recency.Count - 1;
        var key = _recency[last];
        _recency.RemoveAt(last);
        _indexByKey.TryRemove(key);
        return key;
    }
}
