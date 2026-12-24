using DSAExperimentation.DataStructures.Capabilities.Probabilistic;

namespace DSAExperimentation.DataStructures.Associative.Probabilistic;

// Every centroid takes up at most one unit of a scale that is steep near 0 and 1 (Dunning and Ertl, "Computing
// Extremely Accurate Quantiles Using t-Digests"), so centroids are light at both ends and heavy in the middle. Two
// neighbours together take up more than one unit, or they would have been merged. The whole scale is compression / 2
// units long, which leaves at most as many centroids as the compression.
/// <summary>A t-digest quantile sketch with scale-function-bounded centroid weights.</summary>
public sealed class TDigestSketch : IQuantileSketch
{
    private readonly List<(double Mean, double Weight)> _centroids = [];
    private readonly int _maxCentroids;
    private readonly double _compression;
    private double _totalWeight;
    private double _minimum = double.PositiveInfinity;
    private double _maximum = double.NegativeInfinity;

    /// <summary>Builds a t-digest with centroid and compression bounds.</summary>
    /// <param name="maxCentroids">
    /// The maximum centroid count after a compression, at least 4. Up to as many values again wait for the next one.
    /// </param>
    /// <param name="compression">
    /// The scale-function compression parameter, positive. It has no effect above the maximum centroid count.
    /// </param>
    public TDigestSketch(int maxCentroids = 24, double compression = 50.0)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxCentroids, 4);
        if (compression <= 0 || double.IsNaN(compression))
        {
            throw new ArgumentOutOfRangeException(nameof(compression));
        }

        _maxCentroids = maxCentroids;
        _compression = Math.Min(compression, maxCentroids);
    }

    /// <summary>The current centroid count.</summary>
    public int CentroidCount => _centroids.Count;

    /// <summary>The t-digest scale function mapping q in [0,1] to monotone k-size.</summary>
    /// <param name="quantile">The quantile.</param>
    /// <returns>The scale-function value.</returns>
    public static double Scale(double quantile) =>
        (Math.Asin(Math.Clamp((2 * quantile) - 1, -1.0, 1.0)) / Math.PI) + 0.5;

    /// <inheritdoc/>
    public void Add(double value)
    {
        _centroids.Add((value, 1));
        _totalWeight++;
        _minimum = Math.Min(_minimum, value);
        _maximum = Math.Max(_maximum, value);
        if (_centroids.Count > _maxCentroids * 2)
        {
            Compress();
        }
    }

    /// <inheritdoc/>
    public double Quantile(double probability)
    {
        if (probability < 0 || probability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        if (_centroids.Count == 0)
        {
            return double.NaN;
        }

        var ordered = _centroids.OrderBy(centroid => centroid.Mean).ToArray();
        var target = probability * _totalWeight;
        var cumulative = 0.0;
        for (var index = 0; index < ordered.Length; index++)
        {
            var current = ordered[index];
            var center = cumulative + (current.Weight / 2);
            if (target <= center)
            {
                if (index == 0)
                {
                    return _minimum + (target / center * (current.Mean - _minimum));
                }

                var previous = ordered[index - 1];
                var previousCenter = cumulative - (previous.Weight / 2);
                var span = center - previousCenter;
                var fraction = span <= 0 ? 0 : (target - previousCenter) / span;
                return previous.Mean + (Math.Clamp(fraction, 0, 1) * (current.Mean - previous.Mean));
            }

            cumulative += current.Weight;
        }

        var last = ordered[^1];
        var beyond = (target - (_totalWeight - (last.Weight / 2))) / (last.Weight / 2);
        return last.Mean + (Math.Min(1, beyond) * (_maximum - last.Mean));
    }

    private void Compress()
    {
        var ordered = _centroids.OrderBy(centroid => centroid.Mean).ToList();
        _centroids.Clear();
        var cumulative = 0.0;
        var current = ordered[0];
        for (var index = 1; index < ordered.Count; index++)
        {
            var next = ordered[index];
            var weight = current.Weight + next.Weight;
            if (ScaleUnits(cumulative, cumulative + weight) <= 1)
            {
                current = (((current.Mean * current.Weight) + (next.Mean * next.Weight)) / weight, weight);
            }
            else
            {
                _centroids.Add(current);
                cumulative += current.Weight;
                current = next;
            }
        }

        _centroids.Add(current);
    }

    private double ScaleUnits(double fromWeight, double toWeight) =>
        _compression / 2 * (Scale(toWeight / _totalWeight) - Scale(fromWeight / _totalWeight));
}

// A tuple covers the ranks after its predecessor's up to its own. Its own rank is known to be at least the sum of the
// gaps so far, and at most delta more. No tuple's gap and delta together exceed 2 epsilon n, so for every rank there is
// a tuple whose lowest and highest possible ranks are both within epsilon n of it.
/// <summary>A Greenwald-Khanna sketch storing (v, g, delta) rank-error tuples.</summary>
public sealed class GreenwaldKhannaSketch : IQuantileSketch
{
    private readonly List<GkTuple> _tuples = [];
    private readonly double _epsilon;
    private int _count;

    /// <summary>Builds a Greenwald-Khanna sketch with rank-error parameter epsilon.</summary>
    /// <param name="epsilon">The rank-error fraction in (0, 1).</param>
    public GreenwaldKhannaSketch(double epsilon = 0.01)
    {
        if (epsilon <= 0 || epsilon >= 1 || double.IsNaN(epsilon))
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon));
        }

        _epsilon = epsilon;
    }

    /// <summary>The number of retained tuples.</summary>
    public int TupleCount => _tuples.Count;

    /// <summary>The largest error a rank can have now, floor(epsilon n).</summary>
    public int RankErrorBound => LargestSpread / 2;

    private int LargestSpread => (int)Math.Floor(2 * _epsilon * _count);

    /// <inheritdoc/>
    public void Add(double value)
    {
        _count++;
        var insertion = 0;
        while (insertion < _tuples.Count && _tuples[insertion].Value <= value)
        {
            insertion++;
        }

        // An extreme value has a known rank. Any other comes at the latest just before its successor.
        var delta = insertion == 0 || insertion == _tuples.Count
            ? 0
            : _tuples[insertion].Gap + _tuples[insertion].Delta - 1;
        _tuples.Insert(insertion, new GkTuple(value, 1, delta));
        Compress();
    }

    /// <inheritdoc/>
    public double Quantile(double probability)
    {
        if (probability < 0 || probability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        if (_tuples.Count == 0)
        {
            return double.NaN;
        }

        var target = Math.Max(1, (int)Math.Ceiling(probability * _count));
        var lowest = 0;
        var (best, leastError) = (double.NaN, int.MaxValue);
        foreach (var tuple in _tuples)
        {
            lowest += tuple.Gap;
            var error = Math.Max(target - lowest, lowest + tuple.Delta - target);
            if (error < leastError)
            {
                (best, leastError) = (tuple.Value, error);
            }
        }

        return best;
    }

    private void Compress()
    {
        // The first tuple stays by itself, because it is the minimum.
        var threshold = LargestSpread;
        for (var index = _tuples.Count - 1; index > 1; index--)
        {
            var previous = _tuples[index - 1];
            var current = _tuples[index];
            if (previous.Gap + current.Gap + current.Delta <= threshold)
            {
                _tuples[index] = new GkTuple(current.Value, current.Gap + previous.Gap, current.Delta);
                _tuples.RemoveAt(index - 1);
            }
        }

        // Keep every tuple's (g, Δ) summary intact: forced deletion would break the
        // Greenwald-Khanna rank-error invariant and invalidate RankErrorBound.
    }

    private readonly record struct GkTuple(double Value, int Gap, int Delta);
}

/// <summary>A KLL sketch with a compactor hierarchy of weighted levels.</summary>
public sealed class KllSketch : IQuantileSketch
{
    private readonly List<List<double>> _levels = [];
    private readonly int _capacity;
    private long _parity;
    private long _totalWeight;

    /// <summary>Builds a KLL sketch with the specified compactor capacity.</summary>
    /// <param name="capacity">The compactor capacity, at least 2.</param>
    public KllSketch(int capacity = 64)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 2);
        _capacity = capacity;
        _levels.Add([]);
    }

    /// <summary>The number of populated levels.</summary>
    public int LevelCount => _levels.Count(level => level.Count > 0);

    /// <summary>The total weighted item count.</summary>
    public long TotalWeight => _totalWeight;

    /// <summary>The sum of retained items weighted by their compactor level.</summary>
    public long WeightedLevelSum
    {
        get
        {
            var total = 0L;
            for (var level = 0; level < _levels.Count; level++)
            {
                total += _levels[level].Count * (1L << level);
            }

            return total;
        }
    }

    /// <summary>The number of compactions performed.</summary>
    public long CompactionCount { get; private set; }

    /// <inheritdoc/>
    public void Add(double value)
    {
        _levels[0].Add(value);
        _totalWeight++;
        for (var level = 0; level < _levels.Count; level++)
        {
            if (_levels[level].Count < _capacity)
            {
                break;
            }

            Compact(level);
        }
    }

    /// <inheritdoc/>
    public double Quantile(double probability)
    {
        if (probability < 0 || probability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        if (_totalWeight == 0)
        {
            return double.NaN;
        }

        var weighted = new List<(double Value, long Weight)>();
        for (var level = 0; level < _levels.Count; level++)
        {
            var weight = 1L << level;
            foreach (var value in _levels[level])
            {
                weighted.Add((value, weight));
            }
        }

        weighted.Sort((left, right) => left.Value.CompareTo(right.Value));
        var target = probability * _totalWeight;
        var cumulative = 0L;
        foreach (var item in weighted)
        {
            cumulative += item.Weight;
            if (cumulative >= target)
            {
                return item.Value;
            }
        }

        return weighted[^1].Value;
    }

    private void Compact(int level)
    {
        var source = _levels[level];
        var evenCount = source.Count - (source.Count % 2);
        if (evenCount <= 0)
        {
            return;
        }

        if (level + 1 >= _levels.Count)
        {
            _levels.Add([]);
        }

        // Every other item stands for its neighbour too, which holds only when neighbours are adjacent in rank.
        source.Sort();
        var target = _levels[level + 1];
        for (var index = 0; index < evenCount; index++)
        {
            if (((index + _parity) & 1) == 0)
            {
                target.Add(source[index]);
            }
        }

        _parity++;
        source.RemoveRange(0, evenCount);
        CompactionCount++;
    }
}

/// <summary>A record comparing a probabilistic structure's accuracy with its space units.</summary>
/// <param name="Name">The structure name.</param>
/// <param name="SpaceUnits">A deterministic memory/state size proxy.</param>
/// <param name="AccuracyError">The observed accuracy error against the exact reference.</param>
public sealed record AccuracyComparison(string Name, int SpaceUnits, double AccuracyError);

/// <summary>Strategy-swap accuracy-versus-space comparison against exact set/count references.</summary>
public static class ProbabilisticAccuracyExperiment
{
    /// <summary>Runs Bloom, HyperLogLog and count-min sketches against exact references.</summary>
    /// <param name="stream">The seeded workload stream.</param>
    /// <param name="queries">The probe items.</param>
    /// <returns>One accuracy/space record per structure.</returns>
    public static IReadOnlyList<AccuracyComparison> Compare(IReadOnlyList<int> stream, IReadOnlyList<int> queries)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(queries);
        var exact = new HashSet<int>(stream);
        var bloom = new BloomFilter<int>(512, 3);
        var hll = new HyperLogLog<int>(64);
        var countMin = new CountMinSketch<int>(256, 4);
        var exactCounts = new Dictionary<int, long>();

        foreach (var item in stream)
        {
            bloom.Add(item);
            hll.Add(item);
            countMin.Add(item);
            exactCounts[item] = exactCounts.TryGetValue(item, out var count) ? count + 1 : 1;
        }

        var falsePositives = queries.Count(query => bloom.MightContain(query) && !exact.Contains(query));
        var bloomError = queries.Count == 0 ? 0 : (double)falsePositives / queries.Count;
        var hllError = exact.Count == 0 ? 0 : Math.Abs(hll.Estimate - exact.Count) / (double)exact.Count;
        var countError = queries.Count == 0
            ? 0
            : queries.Max(query =>
                Math.Abs(countMin.Estimate(query) - (exactCounts.TryGetValue(query, out var c) ? c : 0)))
                / (double)Math.Max(1, stream.Count);

        return
        [
            new AccuracyComparison("BloomFilter", 512, bloomError),
            new AccuracyComparison("HyperLogLog", 64, hllError),
            new AccuracyComparison("CountMinSketch", 256 * 4, countError),
        ];
    }
}
