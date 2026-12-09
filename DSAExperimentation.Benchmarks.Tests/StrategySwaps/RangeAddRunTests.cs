using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The range-add loop sums each step's range after its addition.
public sealed partial class RangeAddRunTests
{
    private const int Length = 3;

    private static readonly (int Left, int Right, long Delta)[] Additions = [(0, 2, 5), (1, 1, 3)];
    private static readonly (int Left, int Right)[] Queries = [(0, 0), (0, 2)];
    private static readonly long[] Sums = [5, 18];

    [Fact]
    public void Of_EachStep_SeesItsAddition() =>
        Assert.Equal(Sums, RangeAddRun.Of(new RangeAddArray<long>(Length), new RangeAddWorkload(Length, Additions, Queries)));
}
