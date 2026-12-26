using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Relations.Maps.Probabilistic;

/// <summary>Counts items in rows of shared counters, one counter of each row for an item, and estimates how often each came.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
/// <typeparam name="TReading">
/// How items count and how the rows are read: <see cref="LeastOfRows"/> for a count-min sketch, <see cref="MedianOfSignedRows"/>
/// for a count sketch.
/// </typeparam>
public sealed class FrequencySketch<TItem, TReading> : IFrequencySketch<TItem>
    where TReading : struct, ISketchReading
{
    private const int MostRowsOnTheStack = 16;

    private readonly long[] _counters;

    /// <summary>Builds a sketch that has counted nothing.</summary>
    /// <param name="width">The number of counters in a row, at least 1. More of them make a collision rarer.</param>
    /// <param name="depth">The number of rows, at least 1. More of them make a bad estimate rarer.</param>
    public FrequencySketch(int width, int depth)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depth);
        (Width, Depth, _counters) = (width, depth, new long[checked(width * depth)]);
    }

    /// <summary>The number of counters in a row.</summary>
    public int Width { get; }

    /// <summary>The number of rows.</summary>
    public int Depth { get; }

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        var probes = ProbeSequence.Of(item);

        for (var row = 0; row < Depth; row++)
        {
            CounterOf(probes, row) += TReading.SignOf(probes.Hash, row);
        }
    }

    /// <inheritdoc/>
    public long Estimate(TItem item)
    {
        var probes = ProbeSequence.Of(item);
        var counters = Depth <= MostRowsOnTheStack ? stackalloc long[Depth] : new long[Depth];

        for (var row = 0; row < Depth; row++)
        {
            counters[row] = CounterOf(probes, row) * TReading.SignOf(probes.Hash, row);
        }

        return TReading.Estimate(counters);
    }

    /// <summary>Halves every counter, rounding towards zero, so that what was added long ago counts for less.</summary>
    public void Halve()
    {
        foreach (ref var counter in _counters.AsSpan())
        {
            counter /= 2;
        }
    }

    private ref long CounterOf(ProbeSequence probes, int row) => ref _counters[(row * Width) + probes.At(row, Width)];
}
