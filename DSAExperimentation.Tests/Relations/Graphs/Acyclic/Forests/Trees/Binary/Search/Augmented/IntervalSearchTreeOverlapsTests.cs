using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// IntervalSearchTreeOverlaps over a few intervals: each member once; the interval-overlap contract suite holds the
// laws.
public sealed partial class IntervalSearchTreeOverlapsTests
{
    private const int Seed = 3;

    [Fact]
    public void Count_IsTheIntervalsAdded()
    {
        var intervals = new IntervalSearchTreeOverlaps(new Random(Seed));
        intervals.Add(1, 2);
        intervals.Add(4, 6);

        Assert.Equal(2, intervals.Count);
    }

    [Fact]
    public void Add_ThenHasOverlap_FindsIt()
    {
        var intervals = new IntervalSearchTreeOverlaps(new Random(Seed));
        intervals.Add(5, 9);

        Assert.True(intervals.HasOverlap(9, 12));
    }

    [Fact]
    public void HasOverlap_NothingAdded_IsFalse() => Assert.False(new IntervalSearchTreeOverlaps(new Random(Seed)).HasOverlap(0, 100));
}
