using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The point-add workload: one value, one addition and one range per position, every range ordered inside.
public sealed partial class PointAddWorkloadTests
{
    private const int Length = 30;

    [Fact]
    public void Build_OneStepPerPosition()
    {
        var workload = PointAddWorkload.Build(Length);

        Assert.Equal((Length, Length, Length), (workload.Values.Length, workload.Additions.Length, workload.Queries.Length));
    }

    [Fact]
    public void Build_EveryRangeIsOrderedInside() =>
        Assert.All(PointAddWorkload.Build(Length).Queries, range => Assert.True(range.Left >= 0 && range.Left <= range.Right && range.Right < Length));
}
