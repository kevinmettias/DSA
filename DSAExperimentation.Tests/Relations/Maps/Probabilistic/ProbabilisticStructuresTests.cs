using DSAExperimentation.Products.Sequences.Sampling;
using DSAExperimentation.Relations.Maps.Probabilistic;

namespace DSAExperimentation.Tests.Relations.Maps.Probabilistic;

// W2 probabilistic structures: Bloom, counting Bloom and cuckoo filters have no false negatives;
// HyperLogLog estimates a seeded distinct count within a small relative error; count-min keeps
// point frequencies within the width bound; Misra-Gries and space-saving retain a heavy hitter;
// reservoir sampling is deterministic and complete for a seeded workload.
public sealed class ProbabilisticStructuresTests
{
    [Fact]
    public void MembershipFilters_HaveNoFalseNegatives()
    {
        IMembershipFilter<int> bloom = new BloomFilter<int>(256, 3);
        var counting = new CountingBloomFilter<int>(256, 3);
        IMembershipFilter<string> cuckoo = new CuckooFilter<string>(64);

        for (var value = 0; value < 80; value++)
        {
            bloom.Add(value);
            counting.Add(value);
        }

        for (var value = 100; value < 120; value++)
        {
            cuckoo.Add($"item-{value}");
        }

        for (var value = 0; value < 80; value++)
        {
            Assert.True(bloom.MightContain(value));
            Assert.True(counting.MightContain(value));
        }

        for (var value = 100; value < 120; value++)
        {
            Assert.True(cuckoo.MightContain($"item-{value}"));
        }

        counting.Remove(10);
        Assert.True(bloom.MightContain(10));
    }

    [Fact]
    public void HyperLogLog_EstimatesDistinctCountWithinBound()
    {
        ICardinalityEstimator<int> sketch = new HyperLogLog<int>(64);

        for (var value = 0; value < 200; value++)
        {
            sketch.Add(value);
        }

        for (var value = 0; value < 100; value++)
        {
            sketch.Add(value);
        }

        Assert.InRange(sketch.Estimate, 150, 250);
    }

    [Fact]
    public void CountMin_AndHeavyHitters_TrackSeededWorkload()
    {
        IFrequencySketch<int> sketch = new FrequencySketch<int, LeastOfRows>(512, 4);
        var misra = new HeavyHitters<int, CountAllDown>(3);
        var space = new HeavyHitters<int, TakeOverTheLeast>(4);

        for (var iteration = 0; iteration < 100; iteration++)
        {
            sketch.Add(7);
            misra.Add(7);
            space.Add(7);
        }

        for (var value = 0; value < 40; value++)
        {
            sketch.Add(value);
            misra.Add(value);
            space.Add(value);
        }

        Assert.InRange(sketch.Estimate(7), 100, 140);
        Assert.Contains(7, misra.Candidates);
        Assert.True(space.Estimate(7) > 0);

        var countSketch = new FrequencySketch<int, MedianOfSignedRows>(128, 5);
        for (var iteration = 0; iteration < 100; iteration++)
        {
            countSketch.Add(7);
        }

        for (var value = 0; value < 40; value++)
        {
            countSketch.Add(value);
        }

        Assert.InRange(countSketch.Estimate(7), 80, 120);
        Assert.True(countSketch.Estimate(7) > countSketch.Estimate(99));
    }

    // In a count sketch (Charikar, Chen and Farach-Colton) the other items of a bucket count up or down at random, so
    // the estimate of an item is right on average and off by about the square root of (sum of squares / width). Here
    // 6400 single items fall into 64 buckets, which gives a deviation of 10. If all signs were equal, each absent item
    // would be estimated at 100.
    [Fact]
    public void CountSketch_ErrorsCancelAcrossTheItemsOfABucket()
    {
        var sketch = new FrequencySketch<int, MedianOfSignedRows>(64, 1);
        for (var item = 0; item < 6400; item++)
        {
            sketch.Add(item);
        }

        double[] estimates = [.. Enumerable.Range(10000, 4000).Select(item => (double)sketch.Estimate(item))];

        Assert.InRange(estimates.Average(), -2.0, 2.0);
        Assert.InRange(Math.Sqrt(estimates.Average(estimate => estimate * estimate)), 5.0, 20.0);
    }

    [Fact]
    public void QuantileSketches_ApproximateMedianWithinBound()
    {
        IQuantileSketch[] sketches =
        [
            new TDigestSketch(),
            new GreenwaldKhannaSketch(),
            new KllSketch(),
        ];

        foreach (var sketch in sketches)
        {
            for (var value = 0; value <= 100; value++)
            {
                sketch.Add(value);
            }

            Assert.InRange(sketch.Quantile(new(0.5)), 40, 60);
        }
    }

    [Fact]
    public void QuantileSketchMechanisms_ExposeDistinctStateAndBounds()
    {
        var tdigest = new TDigestSketch(8, 20);
        var gk = new GreenwaldKhannaSketch(0.01);
        var kll = new KllSketch(16);
        for (var value = 0; value <= 500; value++)
        {
            tdigest.Add(value);
            gk.Add(value);
            kll.Add(value);
        }

        Assert.True(tdigest.CentroidCount <= 16);
        Assert.True(TDigestSketch.Scale(0.25) < TDigestSketch.Scale(0.75));
        Assert.InRange(tdigest.Quantile(new(0.5)), 230, 270);
        Assert.True(gk.TupleCount < 501);
        Assert.True(gk.RankErrorBound <= 10);
        Assert.InRange(gk.Quantile(new(0.5)), 230, 270);
        Assert.True(kll.CompactionCount > 0);
        Assert.True(kll.LevelCount > 1);
        Assert.Equal(501, kll.TotalWeight);
        Assert.InRange(kll.Quantile(new(0.5)), 220, 280);

        var oddKll = new KllSketch(3);
        for (var value = 0; value <= 20; value++)
        {
            oddKll.Add(value);
        }

        Assert.Equal(21, oddKll.TotalWeight);
        Assert.Equal(oddKll.TotalWeight, oddKll.WeightedLevelSum);
        Assert.InRange(oddKll.Quantile(new(0.5)), 5, 15);

        for (var probability = 0.1; probability <= 0.9; probability += 0.2)
        {
            var quantile = gk.Quantile(new(probability));
            var rankError = Math.Abs(quantile - (probability * 501));
            Assert.True(
                rankError <= gk.RankErrorBound,
                $"GK rank error {rankError} exceeded bound {gk.RankErrorBound} for q={probability}");
        }
    }

    [Fact]
    public void AccuracyExperiment_RecordsErrorsWithinBounds()
    {
        int[] stream = Enumerable.Range(0, 120).Select(value => value % 60).ToArray();
        int[] queries = Enumerable.Range(0, 30).ToArray();
        var results = ProbabilisticAccuracyExperiment.Compare(stream, queries);

        Assert.Equal(3, results.Count);
        Assert.All(results, result => Assert.InRange(result.AccuracyError, 0, 0.2));
    }

    [Fact]
    public void ReservoirSampler_IsDeterministicAndCorrectSize()
    {
        int[] stream = Enumerable.Range(0, 50).ToArray();
        var first = ReservoirSampler.Sample(stream, 8, seed: 1234);
        var second = ReservoirSampler.Sample(stream, 8, seed: 1234);

        Assert.Equal(first, second);
        Assert.Equal(8, first.Length);
        Assert.Equal(8, first.Distinct().Count());
        Assert.All(first, item => Assert.Contains(item, stream));
        Assert.Equal(50, ReservoirSampler.Sample(stream, 100, seed: 1).Length);
    }

    [Fact]
    public void Halve_CountedItems_CountHalfAsMuchRoundedDown()
    {
        var sketch = new FrequencySketch<int, LeastOfRows>(512, 4);

        for (var time = 0; time < 7; time++)
        {
            sketch.Add(1);
        }

        sketch.Add(2);
        sketch.Halve();

        Assert.Equal(3, sketch.Estimate(1));
        Assert.Equal(0, sketch.Estimate(2));
    }
}
