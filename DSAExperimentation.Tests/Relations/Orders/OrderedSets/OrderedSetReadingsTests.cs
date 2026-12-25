using DSAExperimentation.Products.Sequences.Sorted;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Tests.Relations.Orders.OrderedSets;

// The spread follows the extremes through insertions and deletions, and is zero while the set is empty.
public sealed partial class OrderedSetReadingsTests
{
    [Fact]
    public void SpreadsAfterEach_InsertionsAndDeletions_FollowTheExtremes() =>
        Assert.Equal([0L, 6, 8, 2, 0], OrderedSetReadings.SpreadsAfterEach(new SortedArraySet<int>(), [(5, false), (11, false), (3, false), (11, true), (3, true)]));
}
