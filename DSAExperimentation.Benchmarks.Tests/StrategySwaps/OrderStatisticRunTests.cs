using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Sorted;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The order-statistic loop queries after every fourth insert: over 1 2 3 4 the middle rank's member is 3 and the
// first value's rank is 0.
public sealed partial class OrderStatisticRunTests
{
    private static readonly int[] Values = [1, 2, 3, 4];
    private static readonly int[] Answers = [3, 0];

    [Fact]
    public void Of_FourValues_SelectsTheMiddleAndRanksTheFirst() => Assert.Equal(Answers, OrderStatisticRun.Of(new SortedArraySet<int>(), Values));
}
