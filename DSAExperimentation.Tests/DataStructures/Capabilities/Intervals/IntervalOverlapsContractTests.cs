using DSAExperimentation.DataStructures.Capabilities.Intervals;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Intervals;

// The interval-overlap laws (IIntervalOverlaps; program S), held by every implementation - the merged sorted array,
// the interval search tree, coverage counts in three range-add structures and the scanned list - over seeded scripts
// of closed intervals inside a small universe, every query interval checked against a list model after every add:
// nothing overlaps an empty collection, a shared endpoint is an overlap, and neighbouring integers are not.
public abstract class IntervalOverlapsContractTests<TOverlaps>
    where TOverlaps : IIntervalOverlaps<int>
{
    private const int Universe = 40;
    private const int Seed = 729;
    private const int Scripts = 15;
    private const int Adds = 10;
    private const int LongestInterval = 8;

    [Fact]
    public void HasOverlap_AfterEveryAddOfAScript_AgreesWithTheModel()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var overlaps = Create(Universe);
            var model = new List<(int Start, int End)>();

            for (var add = 0; add < Adds; add++)
            {
                var start = random.Next(Universe - LongestInterval);
                var end = start + random.Next(LongestInterval);
                overlaps.Add(start, end);
                model.Add((start, end));
                AssertEveryQueryIs(model, overlaps);
            }
        }
    }

    [Fact]
    public void HasOverlap_NothingAdded_IsFalse() => Assert.False(Create(Universe).HasOverlap(0, Universe - 1));

    [Fact]
    public void HasOverlap_ASharedEndpoint_IsAnOverlap()
    {
        var overlaps = Create(Universe);
        overlaps.Add(10, 20);

        Assert.Equal((true, true), (overlaps.HasOverlap(20, 30), overlaps.HasOverlap(5, 10)));
    }

    [Fact]
    public void HasOverlap_NeighbouringIntegers_AreNoOverlap()
    {
        var overlaps = Create(Universe);
        overlaps.Add(10, 20);

        Assert.Equal((false, false), (overlaps.HasOverlap(21, 30), overlaps.HasOverlap(5, 9)));
    }

    // The implementation under test, empty, over at least the points 0 to universe - 1.
    protected abstract TOverlaps Create(int universe);

    private static void AssertEveryQueryIs(List<(int Start, int End)> model, TOverlaps overlaps)
    {
        for (var start = 0; start < Universe; start++)
        {
            for (var end = start; end < Universe; end++)
            {
                var expected = model.Exists(interval => interval.Start <= end && start <= interval.End);
                Assert.Equal(expected, overlaps.HasOverlap(start, end));
            }
        }
    }
}
