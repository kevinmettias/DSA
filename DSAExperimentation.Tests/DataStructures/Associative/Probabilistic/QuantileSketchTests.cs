using DSAExperimentation.DataStructures.Associative.Probabilistic;

namespace DSAExperimentation.Tests.DataStructures.Associative.Probabilistic;

public sealed class QuantileSketchTests
{
    private const int Seed = 20261223;

    // Greenwald and Khanna, "Space-Efficient Online Computation of Quantile Summaries" (2001): the answer's rank is
    // within epsilon n of the rank asked for, and the summary holds at most 11 log2(2 epsilon n) / (2 epsilon) tuples.
    // The rank of a repeated value is any of the positions it takes in the sorted stream.
    [Theory]
    [InlineData(0.01)]
    [InlineData(0.05)]
    [InlineData(0.1)]
    [InlineData(0.25)]
    public void GreenwaldKhanna_KeepsItsRankErrorOnEveryKindOfStream(double epsilon)
    {
        const int Count = 1000;
        var random = new Random(Seed);
        double[][] streams =
        [
            [.. Enumerable.Range(0, Count).Select(value => (double)value)],
            [.. Enumerable.Range(0, Count).Select(value => (double)-value)],
            [.. Enumerable.Range(0, Count).Select(_ => random.NextDouble())],
            [.. Enumerable.Range(0, Count).Select(_ => (double)random.Next(20))],
            [.. Enumerable.Range(0, Count).Select(value => value % 2 == 0 ? value : (double)-value)],
        ];

        foreach (var stream in streams)
        {
            var sketch = new GreenwaldKhannaSketch(epsilon);
            for (var length = 1; length <= Count; length++)
            {
                sketch.Add(stream[length - 1]);
                if (length > 20 && length % 97 != 0 && length != Count)
                {
                    continue;
                }

                Assert.True(sketch.RankErrorBound <= epsilon * length);
                double[] sorted = [.. stream.Take(length).Order()];
                for (var percent = 0; percent <= 100; percent++)
                {
                    var asked = Math.Max(1, (int)Math.Ceiling(percent / 100.0 * length));
                    Assert.InRange(
                        RankError(sorted, sketch.Quantile(percent / 100.0), asked), 0, sketch.RankErrorBound);
                }
            }

            Assert.InRange(sketch.TupleCount, 1, 11.0 / (2 * epsilon) * Math.Log2(2 * epsilon * Count));
        }
    }

    // A t-digest measures error along Dunning's arcsine scale, on which a centroid takes up at most one unit of
    // compression / 2. Near either end that is a small fraction of the data, so the extreme quantiles are the precise
    // ones.
    [Fact]
    public void TDigest_KeepsItsErrorWithinACentroidOnTheArcsineScale()
    {
        const int Count = 20000;
        const int Compression = 100;
        var random = new Random(Seed);
        double[] stream = [.. Enumerable.Range(0, Count).Select(_ => -Math.Log(1.0 - random.NextDouble()))];
        double[] sorted = [.. stream.Order()];
        var sketch = new TDigestSketch(Compression, Compression);
        foreach (var value in stream)
        {
            sketch.Add(value);
        }

        foreach (var quantile in new[] { 0.0005, 0.001, 0.01, 0.05, 0.1, 0.25, 0.5, 0.75, 0.9, 0.95, 0.99, 0.999, 0.9995 })
        {
            var actual = (double)sorted.Count(value => value <= sketch.Quantile(quantile)) / Count;
            Assert.InRange(Math.Abs(ArcsineScale(actual) - ArcsineScale(quantile)) * Compression / 2, 0.0, 1.0);
        }

        Assert.Equal(sorted[0], sketch.Quantile(0.0));
        Assert.Equal(sorted[^1], sketch.Quantile(1.0));
        Assert.InRange(sketch.CentroidCount, Compression / 2, 2 * Compression);
    }

    private static double ArcsineScale(double quantile) => Math.Asin((2 * quantile) - 1) / Math.PI;

    private static int RankError(double[] sorted, double value, int asked)
    {
        var first = sorted.Count(other => other < value) + 1;
        var last = sorted.Count(other => other <= value);
        Assert.InRange(last, first, sorted.Length);
        return Math.Max(0, Math.Max(first - asked, asked - last));
    }
}
