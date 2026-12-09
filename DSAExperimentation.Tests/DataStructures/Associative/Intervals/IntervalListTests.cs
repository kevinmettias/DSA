using DSAExperimentation.DataStructures.Associative.Intervals;

namespace DSAExperimentation.Tests.DataStructures.Associative.Intervals;

// IntervalList over a few intervals: each member once, and a reversed order through the comparer; the
// interval-overlap contract suite holds the laws.
public sealed partial class IntervalListTests
{
    [Fact]
    public void Count_IsTheIntervalsAdded()
    {
        var intervals = new IntervalList<int>();
        intervals.Add(1, 2);
        intervals.Add(1, 2);

        Assert.Equal(2, intervals.Count);
    }

    [Fact]
    public void Add_ThenHasOverlap_FindsIt()
    {
        var intervals = new IntervalList<int>();
        intervals.Add(5, 9);

        Assert.True(intervals.HasOverlap(9, 12));
    }

    [Fact]
    public void HasOverlap_UnderAReversedOrder_ReadsEndpointsByIt()
    {
        var intervals = new IntervalList<int>(Comparer<int>.Create((first, second) => second.CompareTo(first)));
        intervals.Add(9, 5);

        Assert.Equal((true, false), (intervals.HasOverlap(6, 6), intervals.HasOverlap(4, 1)));
    }
}
