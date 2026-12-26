namespace DSAExperimentation.Transitions.Retention.Caches;

/// <summary>Ranks a key by its last use, so the least recently used one goes first (LRU).</summary>
public readonly struct LastUse : IUseRanking<long>
{
    /// <inheritdoc/>
    public static long Added(long tick) => tick;

    /// <inheritdoc/>
    public static long Used(long rank, long tick) => tick;
}
