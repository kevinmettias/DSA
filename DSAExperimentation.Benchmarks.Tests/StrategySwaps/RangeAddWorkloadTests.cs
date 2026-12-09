using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The range-add workload: one addition and one sum per position, every range ordered inside the sequence.
public sealed partial class RangeAddWorkloadTests
{
    private const int Length = 30;

    [Fact]
    public void Build_OneStepPerPosition() => Assert.Equal((Length, Length), (RangeAddWorkload.Build(Length).Additions.Length, RangeAddWorkload.Build(Length).Queries.Length));

    [Fact]
    public void Build_EveryRangeIsOrderedInside() =>
        Assert.All(RangeAddWorkload.Build(Length).Queries, range => Assert.True(range.Left >= 0 && range.Left <= range.Right && range.Right < Length));
}
