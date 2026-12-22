using DSAExperimentation.Algorithms.Scheduling;
using DSAExperimentation.Algorithms.Sequences.Statistics;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Statistics;

// W8 small additions: majority/Welford/quickselect match their references, sparse set and
// robin-hood map satisfy the existing property contracts, weighted interval scheduling/EDF order
// known tasks, and Freivalds accepts a correct product and rejects a corrupted one.
public sealed class W8SmallAdditionTests
{
    [Fact]
    public void Majority_Welford_AndQuickSelect_MatchReferences()
    {
        Assert.Equal(7, OnlineStatistics.Majority([1, 7, 7, 2, 7]));
        Assert.Null(OnlineStatistics.Majority([1, 2, 3]));
        var (mean, variance) = OnlineStatistics.Welford([1.0, 2.0, 3.0, 4.0]);
        Assert.Equal(2.5, mean, 12);
        Assert.Equal(1.25, variance, 12);

        var values = new[] { 9, 1, 8, 2, 7, 3, 6, 4, 5 };
        Assert.Equal(5, OnlineStatistics.QuickSelect((int[])values.Clone(), 4));
        Assert.Equal(1, OnlineStatistics.QuickSelect((int[])values.Clone(), 0));
        Assert.Equal(9, OnlineStatistics.QuickSelect((int[])values.Clone(), 8));
    }

    [Fact]
    public void SparseSetAndRobinHoodMap_SatisfyProperties()
    {
        IPropertySet<string> set = new SparseSet<string>();
        Assert.True(set.Add("a"));
        Assert.True(set.Add("b"));
        Assert.False(set.Add("a"));
        Assert.True(set.Contains("a"));
        Assert.True(set.Remove("a"));
        Assert.False(set.Contains("a"));
        set.Clear();
        Assert.False(set.Contains("b"));

        var map = new RobinHoodMap<string, int>();
        map.Set("a", 1);
        map.Set("b", 2);
        map.Set("a", 3);
        Assert.True(map.TryGetValue("a", out var value));
        Assert.Equal(3, value);
        Assert.True(map.TryRemove("b"));
        Assert.False(map.TryGetValue("b", out _));
    }

    [Fact]
    public void SchedulingAndFreivalds_ReturnExpectedResults()
    {
        Assert.Equal(
            11,
            SchedulingAlgorithms.WeightedIntervalScheduling(
                [(1, 3, 3), (2, 5, 4), (4, 6, 4), (6, 8, 4)]));
        Assert.Equal(
            ["a", "b"],
            SchedulingAlgorithms.EarliestDeadlineFirst([("b", 2, 1), ("a", 1, 1)]));

        int[][] first = [[1, 2], [3, 4]];
        int[][] second = [[5, 6], [7, 8]];
        int[][] product = [[19, 22], [43, 50]];
        int[][] corrupted = [[19, 22], [43, 51]];

        Assert.True(Freivalds.Verify(first, second, product, 11));
        Assert.False(Freivalds.Verify(first, second, corrupted, 11));
    }
}
