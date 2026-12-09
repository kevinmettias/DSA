using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The range-add laws (IRangeAddRangeQuery; program S), held by every implementation - the range Fenwick tree, the
// lazy segment tree, the difference trees over two point-add structures, the dedicated sum tree and the plain array -
// over seeded scripts of range additions, each followed by every range's sum against an array model; a zero delta
// changes nothing; a range leaving the sequence, or inverted, is refused by both operations.
public abstract class RangeAddRangeQueryContractTests<TRanges>
    where TRanges : IRangeAddRangeQuery<long>
{
    private const int Seed = 1109;
    private const int Scripts = 20;
    private const int Additions = 12;
    private const int LargestLength = 12;
    private const int LargestDelta = 50;

    [Fact]
    public void Query_AfterEveryAdditionOfAScript_IsTheModelsSum()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var length = random.Next(1, LargestLength + 1);
            var ranges = Create(length);
            var model = new long[length];

            for (var addition = 0; addition < Additions; addition++)
            {
                var (left, right) = OrderedPair(random, length);
                var delta = (long)random.Next(-LargestDelta, LargestDelta + 1);
                ranges.RangeAdd(left, right, delta);
                AddToModel(model, left, right, delta);
                AssertEveryRangeIs(model, ranges);
            }
        }
    }

    [Fact]
    public void RangeAdd_AZeroDelta_ChangesNothing()
    {
        var ranges = Create(LargestLength);
        ranges.RangeAdd(0, LargestLength - 1, 0);

        Assert.Equal(0, ranges.Query(0, LargestLength - 1));
    }

    [Fact]
    public void Count_IsTheLength() => Assert.Equal(LargestLength, Create(LargestLength).Count);

    [Fact]
    public void RangeAdd_ARangeLeavingTheSequence_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(LargestLength).RangeAdd(1, LargestLength, 1));

    [Fact]
    public void Query_AnInvertedRange_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(LargestLength).Query(2, 1));

    // The implementation under test, over a sequence of zeros.
    protected abstract TRanges Create(int count);

    private static (int Left, int Right) OrderedPair(Random random, int length)
    {
        var (first, second) = (random.Next(length), random.Next(length));

        return (Math.Min(first, second), Math.Max(first, second));
    }

    private static void AddToModel(long[] model, int left, int right, long delta)
    {
        for (var index = left; index <= right; index++)
        {
            model[index] += delta;
        }
    }

    private static void AssertEveryRangeIs(long[] model, TRanges ranges)
    {
        for (var left = 0; left < model.Length; left++)
        {
            for (var right = left; right < model.Length; right++)
            {
                Assert.Equal(model[left..(right + 1)].Sum(), ranges.Query(left, right));
            }
        }
    }
}
