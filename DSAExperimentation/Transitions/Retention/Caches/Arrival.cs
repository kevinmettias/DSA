namespace DSAExperimentation.Transitions.Retention.Caches;

/// <summary>Ranks a key by when it came in, whatever its uses, so the oldest one goes first (FIFO).</summary>
public readonly struct Arrival : IUseRanking<long>
{
    /// <inheritdoc/>
    public static long Added(long tick) => tick;

    /// <inheritdoc/>
    public static long Used(long rank, long tick) => rank;
}
