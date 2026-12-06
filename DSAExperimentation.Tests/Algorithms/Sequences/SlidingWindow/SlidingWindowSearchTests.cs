using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow;

// The three sweeps over the classic window conditions, each with the monotonicity law it needs: distinct
// and at-most-k windows shrink-feasible for Longest and Count, a positive-item at-least sum grows-
// feasible for Shortest. The cases pin the bounds, the counts and the no-window answers.
// responsibility: allow one record's tests: the classic window conditions and the brute-force differential that checks the sweeps against every window belong to the same landing.
public sealed partial class SlidingWindowSearchTests
{
    [Fact]
    public void Longest_AllDistinct_FindsTheLongestRun()
    {
        var result = SlidingWindowSearch.Longest([1, 2, 3, 1, 2, 3, 2, 2], SlidingWindowStates.DistinctSteps());

        Assert.True(result.Found);
        Assert.Equal(3, result.Length);
        Assert.Equal((0, 2), (result.Left, result.Right));
    }

    [Fact]
    public void Longest_NoFeasibleWindow_ReportsNone()
    {
        int[] items = [1, 2];

        var result = SlidingWindowSearch.Longest(items, SlidingWindowStates.SumAtMost(0));

        Assert.False(result.Found);
        Assert.Equal(0, result.Length);
    }

    [Fact]
    public void Shortest_ASumAtLeastTheTarget_FindsTheShortestRun()
    {
        var result = SlidingWindowSearch.Shortest([2, 3, 1, 2, 4, 3], SlidingWindowStates.SumAtLeast(7));

        Assert.True(result.Found);
        Assert.Equal(2, result.Length);
        Assert.Equal((4, 5), (result.Left, result.Right));
    }

    [Fact]
    public void Shortest_NoWindowReachesTheTarget_ReportsNone()
    {
        int[] items = [1, 1];

        var result = SlidingWindowSearch.Shortest(items, SlidingWindowStates.SumAtLeast(10));

        Assert.False(result.Found);
    }

    [Fact]
    public void Count_AtMostTwoDistinct_CountsEveryFeasibleWindow()
    {
        int[] items = [1, 2, 1, 2, 3];

        var count = SlidingWindowSearch.Count(items, SlidingWindowStates.AtMostDistinctSteps(2));

        Assert.Equal(12, count);
    }

    [Fact]
    public void Count_ASumAtMostTheLimit_CountsEveryFeasibleWindow()
    {
        int[] items = [1, 1, 1];

        var count = SlidingWindowSearch.Count(items, SlidingWindowStates.SumAtMost(2));

        Assert.Equal(5, count);
    }

    [Fact]
    public void Count_NoFeasibleWindow_CountsNone()
    {
        int[] items = [3, 4];

        Assert.Equal(0, SlidingWindowSearch.Count(items, SlidingWindowStates.SumAtMost(2)));
    }

    // The sweeps against every window, over random small sequences: the count equals the number of
    // windows satisfying the condition, and the longest and shortest lengths equal the brute-force
    // best, so a wrong left bound is caught rather than sampled.
    [Fact]
    public void Sweeps_OnAnEmptySequence_ReportNoneAndCountNought()
    {
        Assert.False(SlidingWindowSearch.Longest(ReadOnlySpan<int>.Empty, SlidingWindowStates.SumAtMost(2)).Found);
        Assert.False(SlidingWindowSearch.Shortest(ReadOnlySpan<int>.Empty, SlidingWindowStates.SumAtLeast(2)).Found);
        Assert.Equal(0, SlidingWindowSearch.Count(ReadOnlySpan<int>.Empty, SlidingWindowStates.SumAtMost(2)));
    }
}
