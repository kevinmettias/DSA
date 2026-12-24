using DSAExperimentation.DataStructures.Associative.Probabilistic;

namespace DSAExperimentation.Tests.DataStructures.Associative.Probabilistic;

// A compaction keeps every other item of a sorted level, so it moves any rank by at most that level's weight, whatever
// order the items came in.
public sealed partial class KllSketchTests
{
    private const int Seed = 20261223;
    private const int ItemCount = 4_096;

    [Fact]
    public void Quantile_AlternatingZerosAndOnes_FindsTheOnes()
    {
        var sketch = new KllSketch();
        for (var index = 0; index < 64; index++)
        {
            sketch.Add(index % 2);
        }

        Assert.Equal(0, sketch.Quantile(0.01));
        Assert.Equal(1, sketch.Quantile(0.99));
    }

    [Theory]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(256)]
    public void Quantile_AnyInsertionOrder_StaysWithinTheCompactionsRankError(int capacity)
    {
        var random = new Random(Seed);
        int[] rising = [.. Enumerable.Range(0, ItemCount)];
        int[] interleaved = [.. rising.Select(value => value % 2 == 0 ? value / 2 : ItemCount - 1 - (value / 2))];
        var shuffled = (int[])rising.Clone();
        random.Shuffle(shuffled);
        foreach (var order in new[] { rising, [.. rising.Reverse()], interleaved, shuffled })
        {
            var sketch = new KllSketch(capacity);
            foreach (var value in order)
            {
                sketch.Add(value);
            }

            // Level h compacts at most n / (capacity - 1) / 2^h times, each moving a rank by at most 2^h, and an item of
            // the top level stands for 2^levels ranks.
            var levels = int.Log2(ItemCount / capacity) + 1;
            var bound = (levels * ((ItemCount / (capacity - 1)) + 1)) + (1 << levels);
            Assert.Equal(ItemCount, sketch.WeightedLevelSum);
            for (var probability = 0.05; probability < 1; probability += 0.05)
            {
                Assert.InRange(sketch.Quantile(probability) - (probability * ItemCount), -bound, bound);
            }
        }
    }
}
