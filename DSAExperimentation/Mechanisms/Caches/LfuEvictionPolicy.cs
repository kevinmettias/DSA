using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.Mechanisms.Caches;

// Least frequently used as a policy (program S; the composed arm of LFU eviction): the frequency buckets LfuCache keeps
// beside its own map, kept here behind IEvictionPolicy - a list of keys per use count, the most recent at each list's
// front, a map from each key to its node and count, and the least count held. PolicyCache's storage and these buckets
// are then two structures where LfuCache's are one, so every use looks its key up twice; that split, with the
// components held equal, is what the benchmark measures against the dedicated cache. A removal can empty the least
// bucket, so the victim search moves up to the next count that holds a key.
//
// A struct whose state lives in the ledger it references, so a copy shares one history and PolicyCache can take it as
// a type argument. Build it with new(): the default value holds no ledger.
// value-sharing: allow -- a policy's history lives behind the ledger it references so that PolicyCache can
// take the policy as a struct type argument and a copy is meant to share one history, the same shape
// FifoEvictionPolicy and MruEvictionPolicy take.
/// <summary>An eviction policy that gives up the key used least often, the least recent among equal counts.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct LfuEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private readonly Ledger _ledger = new();

    /// <summary>Creates a policy with no key recorded.</summary>
    public LfuEvictionPolicy()
    {
    }

    /// <summary>Moves a used key to the front of the next count's list.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
        if (!_ledger.Nodes.TryGetValue(key, out var node))
        {
            return;
        }

        Unlink(node);
        node.Value = (key, node.Value.Count + 1);
        Bucket(node.Value.Count).AddFront(node);
    }

    /// <summary>Records a new key, used once, at the front of the first count's list.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key)
    {
        var node = new DoublyLinkedListNode<(TKey Key, int Count)> { Value = (key, 1) };
        Bucket(1).AddFront(node);
        _ledger.Nodes.Set(key, node);
        _ledger.LeastCount = 1;
    }

    /// <summary>Forgets a key the cache removed.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key)
    {
        if (_ledger.Nodes.TryGetValue(key, out var node))
        {
            Unlink(node);
            _ledger.Nodes.TryRemove(key);
        }
    }

    /// <summary>Names the least recent key of the least count, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_ledger.Nodes.Count == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var (count, least) = LeastBucket();
        var victim = least.PopBack().Value.Key;
        DropIfEmpty(count, least);
        _ledger.Nodes.TryRemove(victim);
        return victim;
    }

    // The list of the least count any key has, the recorded least moving up past counts a removal emptied.
    private (int Count, DoublyLinkedList<(TKey Key, int Count)> Bucket) LeastBucket()
    {
        DoublyLinkedList<(TKey Key, int Count)> bucket;

        while (!_ledger.Buckets.TryGetValue(_ledger.LeastCount, out bucket))
        {
            _ledger.LeastCount++;
        }

        return (_ledger.LeastCount, bucket);
    }

    private void Unlink(DoublyLinkedListNode<(TKey Key, int Count)> node)
    {
        _ledger.Buckets.TryGetValue(node.Value.Count, out var bucket);
        bucket.Remove(node);
        DropIfEmpty(node.Value.Count, bucket);
    }

    // An emptied list leaves the map, so the buckets hold only counts some key has.
    private void DropIfEmpty(int count, DoublyLinkedList<(TKey Key, int Count)> bucket)
    {
        if (bucket.Count == 0)
        {
            _ledger.Buckets.TryRemove(count);
        }
    }

    private DoublyLinkedList<(TKey Key, int Count)> Bucket(int count)
    {
        if (!_ledger.Buckets.TryGetValue(count, out var bucket))
        {
            bucket = new();
            _ledger.Buckets.Set(count, bucket);
        }

        return bucket;
    }

    private sealed class Ledger
    {
        public HashMap<TKey, DoublyLinkedListNode<(TKey Key, int Count)>> Nodes { get; } = new();

        public HashMap<int, DoublyLinkedList<(TKey Key, int Count)>> Buckets { get; } = new();

        public int LeastCount { get; set; }
    }
}
