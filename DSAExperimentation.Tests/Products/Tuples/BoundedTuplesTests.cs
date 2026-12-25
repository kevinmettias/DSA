using DSAExperimentation.Products.Tuples;

namespace DSAExperimentation.Tests.Products.Tuples;

public sealed class BoundedTuplesTests
{
    [Fact]
    public void Below_ListsEveryTupleTheLastEntryFastest() =>
        Assert.Equal([[0, 0], [0, 1], [0, 2], [1, 0], [1, 1], [1, 2]], BoundedTuples.Below([2, 3]));

    [Fact]
    public void Below_OneSize_CountsInThatBase() =>
        Assert.Equal(
            Enumerable.Range(0, 27),
            BoundedTuples.Below(3, 3).Select(digits => digits.Aggregate(0, (number, digit) => (number * 3) + digit)));

    [Fact]
    public void Below_NoEntries_GivesTheEmptyTuple() => Assert.Equal([[]], BoundedTuples.Below([]));

    [Fact]
    public void Below_AnEntryWithoutValues_GivesNoTuple() => Assert.Empty(BoundedTuples.Below([2, 0, 3]));

    [Fact]
    public void Below_GivesEachTupleItsOwnArray()
    {
        int[][] tuples = [.. BoundedTuples.Below(2, 2)];
        tuples[0][0] = 7;

        Assert.Equal([0, 1], tuples[1]);
    }

    [Fact]
    public void Below_ANegativeSizeOrLength_IsRefusedAtOnce()
    {
        Assert.Throws<ArgumentException>(() => BoundedTuples.Below([1, -1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => BoundedTuples.Below(2, -1));
    }
}
