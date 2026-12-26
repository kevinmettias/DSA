namespace DSAExperimentation.Transitions.Retention.Caches;

/// <summary>
/// Ranks a key by how often it was used and then by its last use, so the least frequently used one goes first, and among
/// equals the least recent (LFU).
/// </summary>
public readonly struct UseCount : IUseRanking<(long Count, long Tick)>
{
    /// <inheritdoc/>
    public static (long Count, long Tick) Added(long tick) => (1, tick);

    /// <inheritdoc/>
    public static (long Count, long Tick) Used((long Count, long Tick) rank, long tick) => (rank.Count + 1, tick);
}
