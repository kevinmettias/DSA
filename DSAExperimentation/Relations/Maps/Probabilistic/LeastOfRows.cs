namespace DSAExperimentation.Relations.Maps.Probabilistic;

// The count-min sketch (Cormode and Muthukrishnan). The other items of a counter only ever add to it, so each row reads too
// high or right, and the least row is the nearest. The estimate is never below the count.
/// <summary>Reads the least of an item's counters, which gives a count-min sketch.</summary>
public readonly struct LeastOfRows : ISketchReading
{
    /// <inheritdoc/>
    public static long SignOf(uint hash, int row) => 1;

    /// <inheritdoc/>
    public static long Estimate(Span<long> counters)
    {
        var least = long.MaxValue;

        foreach (var counter in counters)
        {
            least = Math.Min(least, counter);
        }

        return least;
    }
}
