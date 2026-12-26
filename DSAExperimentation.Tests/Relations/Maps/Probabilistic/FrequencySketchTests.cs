using DSAExperimentation.Relations.Maps.Probabilistic;

namespace DSAExperimentation.Tests.Relations.Maps.Probabilistic;

// A sketch against exact counts, for both readings of its rows, and the readings alone.
public sealed class FrequencySketchTests
{
    private const int Items = 300;

    [Fact]
    public void Estimate_FromTheLeastRow_IsNeverBelowTheCount()
    {
        var sketch = new FrequencySketch<int, LeastOfRows>(width: 32, depth: 3);
        var counts = CountsAfterFilling(sketch);

        Assert.All(counts, entry => Assert.True(sketch.Estimate(entry.Key) >= entry.Value));
        Assert.Contains(counts, entry => sketch.Estimate(entry.Key) > entry.Value);
    }

    [Fact]
    public void Estimate_FromSignedRows_IsOnBothSidesOfTheCount()
    {
        var sketch = new FrequencySketch<int, MedianOfSignedRows>(width: 32, depth: 3);
        var counts = CountsAfterFilling(sketch);

        Assert.Contains(counts, entry => sketch.Estimate(entry.Key) > entry.Value);
        Assert.Contains(counts, entry => sketch.Estimate(entry.Key) < entry.Value);
    }

    // Wide enough for the few items, so that nothing they share changes the answer in more than one row.
    [Fact]
    public void Estimate_OfFewItemsInAWideSketch_IsTheCount()
    {
        AssertCountsExactly<LeastOfRows>();
        AssertCountsExactly<MedianOfSignedRows>();
    }

    // More rows than the reading keeps on the stack.
    [Fact]
    public void Estimate_WithManyRows_IsTheCount()
    {
        var sketch = new FrequencySketch<string, LeastOfRows>(width: 8, depth: 40);
        sketch.Add("a");
        sketch.Add("a");

        Assert.Equal(40, sketch.Depth);
        Assert.Equal(8, sketch.Width);
        Assert.Equal(2, sketch.Estimate("a"));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void Constructor_WithNoRowOrNoCounter_Refuses(int width, int depth) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FrequencySketch<int, LeastOfRows>(width, depth));

    [Fact]
    public void Estimate_OfCounters_IsTheLeastOrTheMedian()
    {
        Assert.Equal(-2, LeastOfRows.Estimate([5, -2, 9]));
        Assert.Equal(5, MedianOfSignedRows.Estimate([9, -2, 5]));
        Assert.Equal(6, MedianOfSignedRows.Estimate([9, 5, -2, 7]));
    }

    [Fact]
    public void SignOf_OverManyItems_IsUpAsOftenAsDown()
    {
        for (var row = 0; row < 4; row++)
        {
            var sum = Enumerable.Range(0, 4000).Sum(hash => MedianOfSignedRows.SignOf((uint)hash, row));

            Assert.InRange(sum, -300, 300);
        }

        Assert.Equal(1, LeastOfRows.SignOf(17, row: 3));
    }

    private static void AssertCountsExactly<TReading>()
        where TReading : struct, ISketchReading
    {
        var sketch = new FrequencySketch<int, TReading>(width: 4096, depth: 5);

        foreach (var item in new[] { 1, 2, 2, 3, 3, 3 })
        {
            sketch.Add(item);
        }

        Assert.Equal([0L, 1L, 2L, 3L], Enumerable.Range(0, 4).Select(sketch.Estimate));
    }

    // Item i comes 1 + i % 5 times.
    private static Dictionary<int, long> CountsAfterFilling(IFrequencySketch<int> sketch)
    {
        var counts = Enumerable.Range(0, Items).ToDictionary(item => item, item => 1L + (item % 5));

        foreach (var (item, count) in counts)
        {
            for (var use = 0; use < count; use++)
            {
                sketch.Add(item);
            }
        }

        return counts;
    }
}
