using DSAExperimentation.Products.Sequences;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Transitions.Retention.Caches;

// Eviction by rank over any ordered set (program S; the general arm of LRU and LFU eviction): the ranks of the held keys
// live in an injected IRemovableOrderedSet and the victim is the key under the least one. Whichever ordered set is
// supplied becomes a configuration of the cache, O(log n) a use where the linked order and the buckets are O(1).
//
// A struct whose state lives in the ledger it references, so a copy shares one history and PolicyCache can take it as
// a type argument.
// value-sharing: allow -- a policy's history lives behind the ledger it references so that PolicyCache can
// take the policy as a struct type argument and a copy is meant to share one history, the same shape
// FifoEvictionPolicy and MruEvictionPolicy take.
/// <summary>An eviction policy that gives up the key with the least rank, the ranks kept in an ordered set.</summary>
/// <typeparam name="TKey">The keys.</typeparam>
/// <typeparam name="TRank">The ranks.</typeparam>
/// <typeparam name="TRanks">The ordered set of the ranks.</typeparam>
/// <typeparam name="TRanking">What a use does to a key's rank: <see cref="LastUse"/>, <see cref="UseCount"/>, <see cref="Arrival"/>.</typeparam>
public readonly struct RankedEvictionPolicy<TKey, TRank, TRanks, TRanking> : IVictimSequence<TKey>
    where TKey : notnull
    where TRank : notnull, IComparable<TRank>
    where TRanks : class, IRemovableOrderedSet<TRank>
    where TRanking : struct, IUseRanking<TRank>
{
    private readonly Ledger _ledger;

    /// <summary>Makes a policy that knows no key.</summary>
    /// <param name="ranks">The ordered set to keep the ranks in, which must be empty.</param>
    /// <exception cref="ArgumentException">The set holds a rank.</exception>
    public RankedEvictionPolicy(TRanks ranks)
    {
        ArgumentNullException.ThrowIfNull(ranks);

        EmptyStart.Require(ranks.Count, nameof(ranks));

        _ledger = new Ledger(ranks);
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (_ledger.RankOf.TryGetValue(key, out var rank))
        {
            Forget(key);
            Rank(key, TRanking.Used(rank, _ledger.NextTick++));
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key) => Rank(key, TRanking.Added(_ledger.NextTick++));

    /// <inheritdoc/>
    public void OnRemove(TKey key) => Forget(key);

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        if (!_ledger.Ranks.TryGetMinimum(out var least))
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var victim = _ledger.KeyOf[least];
        Forget(victim);
        return victim;
    }

    private void Rank(TKey key, TRank rank)
    {
        _ledger.Ranks.Insert(rank);
        _ledger.RankOf[key] = rank;
        _ledger.KeyOf[rank] = key;
    }

    private void Forget(TKey key)
    {
        if (_ledger.RankOf.Remove(key, out var rank))
        {
            _ledger.Ranks.TryDelete(rank);
            _ledger.KeyOf.Remove(rank);
        }
    }

    private sealed class Ledger(TRanks ranks)
    {
        public TRanks Ranks { get; } = ranks;

        public Dictionary<TKey, TRank> RankOf { get; } = [];

        public Dictionary<TRank, TKey> KeyOf { get; } = [];

        public long NextTick { get; set; }
    }
}
