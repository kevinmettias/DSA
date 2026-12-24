using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.Mechanisms.Caches;

// Least recently used as a policy (program S; the composed arm of LRU eviction): the recency order LruCache keeps
// beside its own map, kept here behind IEvictionPolicy - the same HashMap and DoublyLinkedList, a list of keys with
// the most recent at the front and a map from each key to its node. PolicyCache's storage and this order are then two
// structures where LruCache's are one, so every use looks its key up twice, once in the cache's map and once here;
// that split, with the components held equal, is what the benchmark measures against the dedicated cache.
//
// A struct whose state lives in the list and map it references, so a copy shares one history and PolicyCache can
// take it as a type argument; with no counter of its own, it needs no ledger around them. Build it with new(): the
// default value holds no list.
// value-sharing: allow -- a policy's history lives behind the list and map it references so that
// PolicyCache can take the policy as a struct type argument and a copy is meant to share one history,
// the same shape FifoEvictionPolicy and MruEvictionPolicy take.
/// <summary>An eviction policy that gives up the key used least recently, a rewrite counting as a use.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct LruEvictionPolicy<TKey> : IVictimPreview<TKey>
    where TKey : notnull
{
    private readonly DoublyLinkedList<TKey> _order = new();
    private readonly HashMap<TKey, DoublyLinkedListNode<TKey>> _nodes = new();

    /// <inheritdoc/>
    public bool IsEmpty => _order.Count == 0;

    /// <inheritdoc/>
    public TKey NextVictim => IsEmpty ? throw new InvalidOperationException(CacheConstants.NoVictimMessage) : _order.Back.Value;

    /// <summary>Creates a policy with no key recorded.</summary>
    public LruEvictionPolicy()
    {
    }

    /// <summary>Moves a used key to the front, the most recent place.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
        if (_nodes.TryGetValue(key, out var node))
        {
            _order.Remove(node);
            _order.AddFront(node);
        }
    }

    /// <summary>Records a new key at the front, the most recent place.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key)
    {
        var node = new DoublyLinkedListNode<TKey> { Value = key };
        _order.AddFront(node);
        _nodes.Set(key, node);
    }

    /// <summary>Forgets a key the cache removed.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key)
    {
        if (_nodes.TryGetValue(key, out var node))
        {
            _order.Remove(node);
            _nodes.TryRemove(key);
        }
    }

    /// <summary>Names the key at the back, the least recently used, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_order.Count == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var victim = _order.PopBack().Value;
        _nodes.TryRemove(victim);
        return victim;
    }
}
