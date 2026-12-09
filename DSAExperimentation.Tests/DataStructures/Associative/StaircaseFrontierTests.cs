using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// The staircase's own cases: an arrival on a stair's X with a lower Y replaces that stair, an arrival below a run of
// stairs drops the whole run, and a point the stair before it dominates stays out. The contract suite holds the rest.
public sealed partial class StaircaseFrontierTests
{
    [Fact]
    public void TryAdd_ALowerPointOnAStairsX_ReplacesThatStair()
    {
        var frontier = Stairs((2, 9), (5, 4));

        frontier.TryAdd((5, 3));

        Assert.Equal((2, false, true), (frontier.Count, frontier.HasCandidate((5, 4)), frontier.HasCandidate((5, 3))));
    }

    [Fact]
    public void TryAdd_APointBelowARun_DropsTheWholeRun()
    {
        var frontier = Stairs((1, 9), (3, 7), (5, 5), (7, 1));

        frontier.TryAdd((2, 4));

        Assert.Equal(3, frontier.Count);
    }

    [Fact]
    public void TryAdd_APointTheStairBeforeDominates_IsRefused() => Assert.False(Stairs((1, 5), (6, 2)).TryAdd((3, 6)));

    [Fact]
    public void HasCandidate_AnEmptyStaircase_IsFalse() => Assert.False(new StaircaseFrontier().HasCandidate((0, 0)));

    [Fact]
    public void Count_OfAnEmptyStaircase_IsZero() => Assert.Equal(0, new StaircaseFrontier().Count);

    private static StaircaseFrontier Stairs(params (int X, int Y)[] points)
    {
        var frontier = new StaircaseFrontier();

        foreach (var point in points)
        {
            frontier.TryAdd(point);
        }

        return frontier;
    }
}
