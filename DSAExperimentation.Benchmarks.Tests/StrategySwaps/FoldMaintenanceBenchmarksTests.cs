using System.Reflection;
using BenchmarkDotNet.Attributes;
using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Times are only worth comparing when the arms do the same work, on each shape and in each round. Of 32 leaves raised by one
// and lowered again, the vertex over all of them sees 1, 2, …, 32 and then 31, 30, …, 0, which is 32² together. The small
// tree of the forest sees the few that stand in it.
public sealed class FoldMaintenanceBenchmarksTests
{
    [Theory]
    [InlineData(FoldMaintenanceBenchmarks.GraphShape.Tree, 1024, 1024)]
    [InlineData(FoldMaintenanceBenchmarks.GraphShape.Hub, 1024, 1024)]
    [InlineData(FoldMaintenanceBenchmarks.GraphShape.Forest, 1, 1023)]
    public void Arms_OnOneShape_AllComeToTheSameTotalInEveryRound(FoldMaintenanceBenchmarks.GraphShape shape, long least, long most)
    {
        var arms = typeof(FoldMaintenanceBenchmarks).GetMethods()
            .Where(method => method.GetCustomAttribute<BenchmarkAttribute>() is not null).ToArray();
        var benchmarks = new FoldMaintenanceBenchmarks { Shape = shape };
        benchmarks.Setup();
        var totals = arms.Concat(arms).Select(arm => (long)arm.Invoke(benchmarks, null)!).Distinct();

        Assert.Equal(7, arms.Length);
        Assert.InRange(Assert.Single(totals), least, most);
    }
}
