using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The fixed-sequence range-query laws (IRangeQuery<int>; program S), held by the scan, prefix sums, Fenwick tree
// and dedicated sum Fenwick tree of the prefix-accumulation experiment: every seeded range answers the model array's
// sum, the count is the sequence length, and an inverted or out-of-range query is refused.
public abstract class PrefixAccumulationContractTests<TQuery>
    where TQuery : IRangeQuery<int>
{
    private const int Seed = 1109;
    private const int Scripts = 20;
    private const int Queries = 16;
    private const int LargestLength = 32;
    private const int LargestValue = 100;

    [Fact]
    public void Query_EverySeededRange_IsTheModelsSum()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var length = random.Next(1, LargestLength + 1);
            var values = Enumerable.Range(0, length).Select(_ => random.Next(-LargestValue, LargestValue + 1)).ToArray();
            var query = Create(values);

            for (var probe = 0; probe < Queries; probe++)
            {
                var (left, right) = OrderedPair(random, length);
                var expected = 0;

                for (var index = left; index <= right; index++)
                {
                    expected += values[index];
                }

                Assert.Equal(expected, query.Query(left, right));
            }
        }
    }

    [Fact]
    public void Count_IsTheLength() => Assert.Equal(LargestLength, Create(new int[LargestLength]).Count);

    [Fact]
    public void Query_AnInvertedRange_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(new int[LargestLength]).Query(2, 1));

    [Fact]
    public void Query_ARangeLeavingTheSequence_IsRefused()
    {
        var query = Create(new int[LargestLength]);

        Assert.Throws<ArgumentOutOfRangeException>(() => query.Query(0, LargestLength));
        Assert.Throws<ArgumentOutOfRangeException>(() => query.Query(-1, 0));
    }

    protected abstract TQuery Create(int[] values);

    private static (int Left, int Right) OrderedPair(Random random, int length)
    {
        var (first, second) = (random.Next(length), random.Next(length));

        return (Math.Min(first, second), Math.Max(first, second));
    }
}
