using DSAExperimentation.Algorithms.Sequences.Selection;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Selection;

// Median-of-medians deterministic selection.
public sealed class MedianOfMediansTests
{
    [Fact]
    public void Select_MatchesSortedOrderForEveryRank()
    {
        int[] values = [9, 1, 5, 3, 7, 2, 8, 4, 6];
        var sorted = values.Order().ToArray();

        for (var rank = 0; rank < values.Length; rank++)
        {
            Assert.Equal(sorted[rank], MedianOfMedians.Select(values, rank));
        }

        int[] duplicates = [3, 1, 3, 2, 3];
        Assert.Equal(1, MedianOfMedians.Select(duplicates, 0));
        Assert.Equal(3, MedianOfMedians.Select(duplicates, 2));
        Assert.Equal(3, MedianOfMedians.Select(duplicates, 4));
    }
}
