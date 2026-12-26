namespace DSAExperimentation.Relations.Maps.Probabilistic;

/// <summary>How a sketch counts an item in its rows and what it makes of the counters it finds there.</summary>
public interface ISketchReading
{
    /// <summary>Says whether an item counts up or down in a row.</summary>
    /// <param name="hash">The item's hash.</param>
    /// <param name="row">The row.</param>
    /// <returns>1 or -1.</returns>
    static abstract long SignOf(uint hash, int row);

    /// <summary>Estimates an item's count from its counters.</summary>
    /// <param name="counters">The item's counter in each row, times its sign there. The method may reorder them.</param>
    /// <returns>The estimate.</returns>
    static abstract long Estimate(Span<long> counters);
}
