using DSAExperimentation.DataStructures.Capabilities.Probabilistic;

namespace DSAExperimentation.DataStructures.Associative.Probabilistic;

/// <summary>A centroid-based approximate quantile sketch.</summary>
public sealed class CentroidQuantileSketch : IQuantileSketch
{
    private readonly List<(double Mean, int Weight)> _centroids = [];
    private readonly int _maxCentroids;

    /// <summary>Builds a centroid sketch with the given centroid bound.</summary>
    /// <param name="maxCentroids">The maximum number of centroids, at least 2.</param>
    public CentroidQuantileSketch(int maxCentroids = 32)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxCentroids, 2);
        _maxCentroids = maxCentroids;
    }

    /// <summary>The current centroid count.</summary>
    public int CentroidCount => _centroids.Count;

    /// <inheritdoc/>
    public void Add(double value)
    {
        if (_centroids.Count == 0)
        {
            _centroids.Add((value, 1));
            return;
        }

        var nearest = 0;
        var bestDistance = double.PositiveInfinity;

        for (var index = 0; index < _centroids.Count; index++)
        {
            var distance = Math.Abs(_centroids[index].Mean - value);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = index;
            }
        }

        var centroid = _centroids[nearest];
        var weight = centroid.Weight + 1;
        _centroids[nearest] = (((centroid.Mean * centroid.Weight) + value) / weight, weight);

        if (_centroids.Count > _maxCentroids)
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
        var total = ordered.Sum(centroid => centroid.Weight);
        var target = probability * total;
        var cumulative = 0;

        foreach (var centroid in ordered)
        {
            cumulative += centroid.Weight;

            if (cumulative >= target)
            {
                return centroid.Mean;
            }
        }

        return ordered[^1].Mean;
    }

    private void Compress()
    {
        var ordered = _centroids.OrderBy(centroid => centroid.Mean).ToArray();
        _centroids.Clear();

        for (var index = 0; index < ordered.Length; index += 2)
        {
            if (index + 1 == ordered.Length)
            {
                _centroids.Add(ordered[index]);
                continue;
            }

            var left = ordered[index];
            var right = ordered[index + 1];
            var weight = left.Weight + right.Weight;
            var mean = ((left.Mean * left.Weight) + (right.Mean * right.Weight)) / weight;
            _centroids.Add((mean, weight));
        }
    }
}

/// <summary>A t-digest quantile sketch with scale-function-bounded centroid weights.</summary>
public sealed class TDigestSketch : IQuantileSketch
{
    private readonly List<(double Mean, double Weight)> _centroids = [];
    private readonly int _maxCentroids;
    private readonly double _compression;
    private double _totalWeight;

    /// <summary>Builds a t-digest with centroid and compression bounds.</summary>
    /// <param name="maxCentroids">The maximum retained centroid count, at least 4.</param>
    /// <param name="compression">The scale-function compression parameter, positive.</param>
    public TDigestSketch(int maxCentroids = 24, double compression = 50.0)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxCentroids, 4);
        if (compression <= 0 || double.IsNaN(compression))
        {
            throw new ArgumentOutOfRangeException(nameof(compression));
        }

        _maxCentroids = maxCentroids;
        _compression = compression;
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
                    return current.Mean;
                }

                var previous = ordered[index - 1];
                var previousCenter = cumulative - (previous.Weight / 2);
                var span = center - previousCenter;
                var fraction = span <= 0 ? 0 : (target - previousCenter) / span;
                return previous.Mean + (Math.Clamp(fraction, 0, 1) * (current.Mean - previous.Mean));
            }

            cumulative += current.Weight;
        }

        return ordered[^1].Mean;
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
            var quantile = (cumulative + current.Weight) / Math.Max(1, _totalWeight);
            var limit = Math.Max(1.0, _totalWeight
                * (_compression <= 1 ? 1 : (Scale(Math.Min(1, quantile + (0.5 / _compression)))
                    - Scale(Math.Max(0, quantile - (0.5 / _compression))))));
            if (current.Weight + next.Weight <= limit)
            {
                var weight = current.Weight + next.Weight;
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
        while (_centroids.Count > _maxCentroids)
        {
            var smallest = 0;
            var smallestWeight = double.PositiveInfinity;
            for (var index = 0; index + 1 < _centroids.Count; index++)
            {
                var weight = _centroids[index].Weight + _centroids[index + 1].Weight;
                if (weight < smallestWeight)
                {
                    smallestWeight = weight;
                    smallest = index;
                }
            }

            var left = _centroids[smallest];
            var right = _centroids[smallest + 1];
            _centroids[smallest] = (
                ((left.Mean * left.Weight) + (right.Mean * right.Weight)) / (left.Weight + right.Weight),
                left.Weight + right.Weight);
            _centroids.RemoveAt(smallest + 1);
        }
    }
}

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

    /// <summary>The current rank-error bound floor(2 epsilon n).</summary>
    public int RankErrorBound => (int)Math.Floor(2 * _epsilon * _count);

    /// <inheritdoc/>
    public void Add(double value)
    {
        _count++;
        var insertion = 0;
        while (insertion < _tuples.Count && _tuples[insertion].Value <= value)
        {
            insertion++;
        }

        var delta = insertion == 0 || insertion == _tuples.Count ? 0 : RankErrorBound;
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

        var target = (int)Math.Ceiling(probability * _count);
        var cumulative = 0;
        foreach (var tuple in _tuples)
        {
            cumulative += tuple.Gap;
            if (cumulative + tuple.Delta >= target)
            {
                return tuple.Value;
            }
        }

        return _tuples[^1].Value;
    }

    private void Compress()
    {
        var threshold = (int)Math.Floor(2 * _epsilon * _count);
        for (var index = _tuples.Count - 1; index > 0; index--)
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
