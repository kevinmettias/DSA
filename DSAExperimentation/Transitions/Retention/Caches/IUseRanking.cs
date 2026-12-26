namespace DSAExperimentation.Transitions.Retention.Caches;

// Every cache that gives up the least of something keeps one number, or a few, for each key and looks for the smallest.
// What makes it LRU, LFU or FIFO is only what a use does to those numbers, and that is what this says. Where the ranks are
// kept is another choice, and any of them serves: an ordered set (RankedEvictionPolicy) or arrays that are scanned
// (ScanCache).
//
// Two held keys never have the same rank, because each rank carries the moment it was given.
/// <summary>What a key in a cache is ranked by. The key with the least rank is the first to go.</summary>
/// <typeparam name="TRank">The ranks.</typeparam>
public interface IUseRanking<TRank>
    where TRank : IComparable<TRank>
{
    /// <summary>The rank of a key that comes in.</summary>
    /// <param name="tick">The moment, which is given once and is later than every moment before.</param>
    /// <returns>Its first rank.</returns>
    static abstract TRank Added(long tick);

    /// <summary>The rank of a held key that is used.</summary>
    /// <param name="rank">Its rank so far.</param>
    /// <param name="tick">The moment.</param>
    /// <returns>Its rank from now on.</returns>
    static abstract TRank Used(TRank rank, long tick);
}
