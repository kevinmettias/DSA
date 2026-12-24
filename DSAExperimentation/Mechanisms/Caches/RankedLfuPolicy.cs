using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Mechanisms.Caches;

// Least frequently used over any ordered set (program S; the general arm of LFU eviction): each key is ranked by its
// use count and then its last use's tick, the ranks live in an injected IRemovableOrderedSet, and the victim is the
// key under the least rank - fewest uses, least recent among equals - so the ordered-set family's arms become the LFU
// cache's configurations, O(log n) a use where the buckets are O(1).
//
// A struct whose state lives in the ledger it references, so a copy shares one history and PolicyCache can take it as
// a type argument.
// value-sharing: allow -- a policy's history lives behind the ledger it references so that PolicyCache can
// take the policy as a struct type argument and a copy is meant to share one history, the same shape
// FifoEvictionPolicy and MruEvictionPolicy take.
/// <summary>An eviction policy that gives up the key used least often, its ranks kept in any ordered set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TRanks">The ordered set holding one (count, tick) rank per key.</typeparam>
public readonly struct RankedLfuPolicy<TKey, TRanks> : IVictimSequence<TKey>
    where TKey : notnull
    where TRanks : class, IRemovableOrderedSet<(long Count, long Tick)>
{
    private const string NotEmptyMessage = "The ordered set of ranks must start empty.";

    private readonly Ledger _ledger;

    /// <summary>Creates a policy with no key recorded, ranking keys in an empty ordered set.</summary>
    /// <param name="ranks">The ordered set the ranks are kept in, empty.</param>
    /// <exception cref="ArgumentException"><paramref name="ranks"/> is not empty.</exception>
    public RankedLfuPolicy(TRanks ranks)
    {
        ArgumentNullException.ThrowIfNull(ranks);

        if (ranks.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(ranks));
        }

        _ledger = new Ledger(ranks);
    }

    /// <summary>Reranks a used key one use higher, at the next tick.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
        if (_ledger.RankOf.TryGetValue(key, out var rank))
        {
            Forget(key);
            Rank(key, rank.Count + 1);
        }
    }

    /// <summary>Ranks a new key as used once, at the next tick.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key) => Rank(key, 1);

    /// <summary>Forgets a key the cache removed.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key) => Forget(key);

    /// <summary>Names the key under the least rank, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        if (!_ledger.Ranks.TryGetMinimum(out var least))
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var victim = _ledger.KeyByTick[least.Tick];
        Forget(victim);
        return victim;
    }

    private void Rank(TKey key, long count)
    {
        var rank = (count, _ledger.NextTick++);
        _ledger.Ranks.Insert(rank);
        _ledger.RankOf[key] = rank;
        _ledger.KeyByTick[rank.Item2] = key;
    }

    private void Forget(TKey key)
    {
        if (_ledger.RankOf.Remove(key, out var rank))
        {
            _ledger.Ranks.TryDelete(rank);
            _ledger.KeyByTick.Remove(rank.Tick);
        }
    }

    private sealed class Ledger(TRanks ranks)
    {
        public TRanks Ranks { get; } = ranks;

        public Dictionary<TKey, (long Count, long Tick)> RankOf { get; } = [];

        public Dictionary<long, TKey> KeyByTick { get; } = [];

        public long NextTick { get; set; }
    }
}
