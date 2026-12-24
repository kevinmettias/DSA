using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Mechanisms.Caches;

// Least recently used over any ordered set (program S; the general arm of LRU eviction): each use stamps its key with
// the next tick, the stamps live in an injected IRemovableOrderedSet, and the victim is the key under the least stamp.
// Recency becomes an ordering question answered by whichever ordered set is supplied - O(log n) a use where the linked
// order is O(1) - so this arm composes the ordered-set family into the cache family, and its rows read the AVL tree,
// the treap and the skip list against the linked list at one job.
//
// A struct whose state lives in the ledger it references, so a copy shares one history and PolicyCache can take it as
// a type argument.
// value-sharing: allow -- a policy's history lives behind the ledger it references so that PolicyCache can
// take the policy as a struct type argument and a copy is meant to share one history, the same shape
// FifoEvictionPolicy and MruEvictionPolicy take.
/// <summary>An eviction policy that gives up the key used least recently, its uses stamped in any ordered set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TStamps">The ordered set holding one stamp per key.</typeparam>
public readonly struct StampedLruPolicy<TKey, TStamps> : IVictimSequence<TKey>
    where TKey : notnull
    where TStamps : class, IRemovableOrderedSet<long>
{
    private const string NotEmptyMessage = "The ordered set of stamps must start empty.";

    private readonly Ledger _ledger;

    /// <summary>Creates a policy with no key recorded, stamping uses in an empty ordered set.</summary>
    /// <param name="stamps">The ordered set the stamps are kept in, empty.</param>
    /// <exception cref="ArgumentException"><paramref name="stamps"/> is not empty.</exception>
    public StampedLruPolicy(TStamps stamps)
    {
        ArgumentNullException.ThrowIfNull(stamps);

        if (stamps.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(stamps));
        }

        _ledger = new Ledger(stamps);
    }

    /// <summary>Restamps a used key with the next tick.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
        Forget(key);
        Stamp(key);
    }

    /// <summary>Stamps a new key with the next tick.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key) => Stamp(key);

    /// <summary>Forgets a key the cache removed.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key) => Forget(key);

    /// <summary>Names the key under the least stamp, the least recently used, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        if (!_ledger.Stamps.TryGetMinimum(out var least))
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var victim = _ledger.KeyByStamp[least];
        Forget(victim);
        return victim;
    }

    private void Stamp(TKey key)
    {
        var stamp = _ledger.NextStamp++;
        _ledger.Stamps.Insert(stamp);
        _ledger.StampOf[key] = stamp;
        _ledger.KeyByStamp[stamp] = key;
    }

    private void Forget(TKey key)
    {
        if (_ledger.StampOf.Remove(key, out var stamp))
        {
            _ledger.Stamps.TryDelete(stamp);
            _ledger.KeyByStamp.Remove(stamp);
        }
    }

    private sealed class Ledger(TStamps stamps)
    {
        public TStamps Stamps { get; } = stamps;

        public Dictionary<TKey, long> StampOf { get; } = [];

        public Dictionary<long, TKey> KeyByStamp { get; } = [];

        public long NextStamp { get; set; }
    }
}
