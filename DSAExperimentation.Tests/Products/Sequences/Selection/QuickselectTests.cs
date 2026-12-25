using DSAExperimentation.Products.Sequences.Selection;

namespace DSAExperimentation.Tests.Products.Sequences.Selection;

public sealed class QuickselectTests
{
    [Fact]
    public void Select_EveryRank_IsTheSortedValueThere()
    {
        int[] values = [9, 1, 8, 2, 7, 3, 6, 4, 5, 5];
        var sorted = values.Order().ToArray();

        Assert.All(Enumerable.Range(0, values.Length), rank => Assert.Equal(sorted[rank], Quickselect.Select([.. values], rank)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void Select_RankOutsideTheValues_Throws(int rank) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Quickselect.Select([3, 1, 2], rank));
}
