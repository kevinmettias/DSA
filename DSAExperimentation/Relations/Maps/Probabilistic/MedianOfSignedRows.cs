using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Relations.Maps.Probabilistic;

// The count sketch (Charikar, Chen and Farach-Colton). Items that share a counter must be as likely to cancel as to add up,
// so the sign depends on the item and not only on the row. Each row is then right on average, and the median of the rows
// leaves out the few that are far off.
/// <summary>Counts items up or down at random and reads the median, which gives a count sketch.</summary>
public readonly struct MedianOfSignedRows : ISketchReading
{
    /// <inheritdoc/>
    public static long SignOf(uint hash, int row) => (new SplitMix64(((ulong)row << 32) | hash).Next() & 1UL) == 0 ? 1 : -1;

    /// <inheritdoc/>
    public static long Estimate(Span<long> counters)
    {
        counters.Sort();
        var middle = counters.Length / 2;

        return counters.Length % 2 == 1 ? counters[middle] : (counters[middle - 1] + counters[middle]) / 2;
    }
}
