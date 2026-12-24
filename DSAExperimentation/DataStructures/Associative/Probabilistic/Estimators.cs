using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.Probabilistic;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.DataStructures.Associative.Probabilistic;

/// <summary>A HyperLogLog cardinality estimator with m power-of-two registers.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class HyperLogLog<TItem> : ICardinalityEstimator<TItem>
{
    private readonly int[] _registers;
    private readonly int _registerBits;

    /// <summary>Builds a HyperLogLog estimator with the given register count.</summary>
    /// <param name="registerCount">A power of two, at least 16.</param>
    public HyperLogLog(int registerCount = 64)
    {
        if (registerCount < 16 || (registerCount & (registerCount - 1)) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(registerCount));
        }

        _registers = new int[registerCount];
        _registerBits = BitOperations.TrailingZeroCount((uint)registerCount);
    }

    /// <inheritdoc/>
    public long Estimate
    {
        get
        {
            var m = _registers.Length;
            var zeros = _registers.Count(register => register == 0);

            if (zeros > 0)
            {
                return (long)Math.Round(m * Math.Log((double)m / zeros));
            }

            var alpha = 0.7213 / (1.0 + (1.079 / m));
            var sum = _registers.Sum(register => Math.Pow(2.0, -register));
            return (long)Math.Round(alpha * m * m / sum);
        }
    }

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        var hash = StableHash.Of(item);
        var index = (int)(hash >> (32 - _registerBits));
        var remaining = hash << _registerBits;
        var rank = remaining == 0 ? 32 - _registerBits : BitOperations.LeadingZeroCount(remaining) + 1;
        _registers[index] = Math.Max(_registers[index], Math.Min(rank, 32 - _registerBits));
    }
}

/// <summary>A count-min frequency sketch with width buckets and depth hash rows.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class CountMinSketch<TItem> : IFrequencySketch<TItem>
{
    private readonly long[][] _counters;
    private readonly int _width;

    /// <summary>Builds a count-min sketch.</summary>
    /// <param name="width">The number of buckets per row, positive.</param>
    /// <param name="depth">The number of rows, positive.</param>
    public CountMinSketch(int width = 256, int depth = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depth);
        _width = width;
        _counters = new long[depth][];

        for (var row = 0; row < depth; row++)
        {
            _counters[row] = new long[width];
        }
    }

    /// <summary>The bucket width.</summary>
    public int Width => _width;

    /// <summary>The number of rows.</summary>
    public int Depth => _counters.Length;

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        for (var row = 0; row < _counters.Length; row++)
        {
            _counters[row][Bucket(item, row)]++;
        }
    }

    /// <inheritdoc/>
    public long Estimate(TItem item)
    {
        var minimum = long.MaxValue;

        for (var row = 0; row < _counters.Length; row++)
        {
            minimum = Math.Min(minimum, _counters[row][Bucket(item, row)]);
        }

        return minimum;
    }

    /// <summary>Halves every counter, rounding down, so that what was added long ago counts for less.</summary>
    public void Halve()
    {
        foreach (var row in _counters)
        {
            for (var bucket = 0; bucket < row.Length; bucket++)
            {
                row[bucket] /= 2;
            }
        }
    }

    private int Bucket(TItem item, int row)
    {
        var first = StableHash.Of(item);
        var second = StableHash.Secondary(item);
        return (int)((first + ((uint)row * second)) % (uint)_width);
    }
}

/// <summary>A count sketch with signed hash buckets and median frequency estimation.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class CountSketch<TItem> : IFrequencySketch<TItem>
{
    private readonly long[][] _counters;
    private readonly int _width;

    /// <summary>Builds a count sketch.</summary>
    /// <param name="width">The number of buckets per row, positive and odd preferred.</param>
    /// <param name="depth">The number of hash rows, positive.</param>
    public CountSketch(int width = 256, int depth = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depth);
        _width = width;
        _counters = new long[depth][];
        for (var row = 0; row < depth; row++)
        {
            _counters[row] = new long[width];
        }
    }

    /// <summary>The bucket width.</summary>
    public int Width => _width;

    /// <summary>The number of rows.</summary>
    public int Depth => _counters.Length;

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        for (var row = 0; row < _counters.Length; row++)
        {
            _counters[row][Bucket(item, row)] += Sign(item, row);
        }
    }

    /// <inheritdoc/>
    public long Estimate(TItem item)
    {
        var estimates = new long[_counters.Length];
        for (var row = 0; row < _counters.Length; row++)
        {
            estimates[row] = _counters[row][Bucket(item, row)] * Sign(item, row);
        }

        Array.Sort(estimates);
        var middle = estimates.Length / 2;
        return estimates.Length % 2 == 1
            ? estimates[middle]
            : (estimates[middle - 1] + estimates[middle]) / 2;
    }

    private int Bucket(TItem item, int row)
    {
        var first = StableHash.Of(item);
        var second = StableHash.Secondary(item);
        return (int)((first + ((uint)row * second)) % (uint)_width);
    }

    // Items that share a bucket must be as likely to cancel as to add up, so the sign depends on the item and not
    // only on the row.
    private static long Sign(TItem item, int row) =>
        (new SplitMix64(((ulong)row << 32) | StableHash.Of(item)).Next() & 1UL) == 0 ? 1 : -1;
}

/// <summary>Misra-Gries heavy-hitter summary with at most k-1 counters.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class MisraGries<TItem>
    where TItem : notnull
{
    private readonly Dictionary<TItem, long> _counters = [];
    private readonly int _limit;

    /// <summary>Builds a Misra-Gries summary with at most k-1 counters.</summary>
    /// <param name="k">The threshold parameter, at least 2.</param>
    public MisraGries(int k = 4)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(k, 2);
        _limit = k - 1;
    }

    /// <summary>The candidate heavy items.</summary>
    public IReadOnlyCollection<TItem> Candidates => _counters.Keys;

    /// <summary>Adds an item occurrence.</summary>
    /// <param name="item">The item.</param>
    public void Add(TItem item)
    {
        if (_counters.TryGetValue(item, out var count))
        {
            _counters[item] = count + 1;
            return;
        }

        if (_counters.Count < _limit)
        {
            _counters[item] = 1;
            return;
        }

        var removed = new List<TItem>();

        foreach (var key in _counters.Keys.ToArray())
        {
            var next = _counters[key] - 1;

            if (next == 0)
            {
                removed.Add(key);
            }
            else
            {
                _counters[key] = next;
            }
        }

        foreach (var key in removed)
        {
            _counters.Remove(key);
        }
    }

    /// <summary>The lower-bound frequency estimate for an item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The counter value, zero when not a candidate.</returns>
    public long Estimate(TItem item) => _counters.TryGetValue(item, out var count) ? count : 0;
}

/// <summary>Space-saving heavy-hitter summary keeping k counters with minimum replacement.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class SpaceSaving<TItem>
    where TItem : notnull
{
    private readonly Dictionary<TItem, long> _counters = [];
    private readonly int _capacity;

    /// <summary>Builds a space-saving summary with the given capacity.</summary>
    /// <param name="capacity">The number of counters, positive.</param>
    public SpaceSaving(int capacity = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _capacity = capacity;
    }

    /// <summary>Adds an item occurrence, replacing the minimum counter when full.</summary>
    /// <param name="item">The item.</param>
    public void Add(TItem item)
    {
        if (_counters.TryGetValue(item, out var count))
        {
            _counters[item] = count + 1;
            return;
        }

        if (_counters.Count < _capacity)
        {
            _counters[item] = 1;
            return;
        }

        var minimum = _counters.MinBy(pair => pair.Value);
        _counters.Remove(minimum.Key);
        _counters[item] = minimum.Value + 1;
    }

    /// <summary>Estimates an item's frequency by its counter, zero when absent.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The estimate.</returns>
    public long Estimate(TItem item) => _counters.TryGetValue(item, out var count) ? count : 0;
}
