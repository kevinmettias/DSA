using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The point-add loop sums each step's range after its addition.
public sealed partial class PointAddRunTests
{
    private static readonly int[] Values = [1, 2, 3];
    private static readonly (int Index, int Delta)[] Additions = [(0, 10), (2, 5)];
    private static readonly (int Left, int Right)[] Queries = [(0, 0), (1, 2)];
    private static readonly int[] Sums = [11, 10];

    [Fact]
    public void Of_EachStep_SeesItsAddition() =>
        Assert.Equal(Sums, PointAddRun.Of(new PointAddArray<int, Addition<int>>(Values), new PointAddWorkload(Values, Additions, Queries)));
}
