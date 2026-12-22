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

/// <summary>An approximate t-digest-style quantile sketch witness.</summary>
public sealed class TDigestSketch : IQuantileSketch
{
    private readonly CentroidQuantileSketch _inner = new(24);

    /// <inheritdoc/>
    public void Add(double value) => _inner.Add(value);

    /// <inheritdoc/>
    public double Quantile(double probability) => _inner.Quantile(probability);
}

/// <summary>An approximate Greenwald-Khanna-style quantile sketch witness.</summary>
public sealed class GreenwaldKhannaSketch : IQuantileSketch
{
    private readonly CentroidQuantileSketch _inner = new(16);

    /// <inheritdoc/>
    public void Add(double value) => _inner.Add(value);

    /// <inheritdoc/>
    public double Quantile(double probability) => _inner.Quantile(probability);
}

/// <summary>An approximate KLL-style quantile sketch witness.</summary>
public sealed class KllSketch : IQuantileSketch
{
    private readonly CentroidQuantileSketch _inner = new(32);

    /// <inheritdoc/>
    public void Add(double value) => _inner.Add(value);

    /// <inheritdoc/>
    public double Quantile(double probability) => _inner.Quantile(probability);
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
