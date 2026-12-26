namespace DSAExperimentation.Relations.Maps.Probabilistic;

// Misra and Gries. The new item and one use of every counted item cancel together, which with m counters is m + 1 uses at
// a time, so it can happen at most n / (m + 1) times in n uses and no count is further than that below the truth. With one
// counter this is the Boyer-Moore majority vote.
/// <summary>Counts every counter down by one and lets go of those that reach zero. Estimates are never too high.</summary>
public readonly struct CountAllDown : IFullCounters
{
    /// <inheritdoc/>
    public static void Admit<TItem>(Dictionary<TItem, long> counters, TItem item)
        where TItem : notnull
    {
        ArgumentNullException.ThrowIfNull(counters);

        foreach (var counted in counters.Keys.ToArray())
        {
            if (counters[counted] == 1)
            {
                counters.Remove(counted);
            }
            else
            {
                counters[counted]--;
            }
        }
    }
}
