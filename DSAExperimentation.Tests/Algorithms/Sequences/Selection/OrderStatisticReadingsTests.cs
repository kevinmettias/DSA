using DSAExperimentation.Algorithms.Sequences.Selection;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Selection;

// The order-statistic readings agree over every implementation: the running second smallest of 5 1 4 1 3 reads
// 5 4 4 3 once two distinct values are held, and the ranks on arrival count the distinct smaller values before.
public sealed partial class OrderStatisticReadingsTests
{
    private static readonly int[] Values = [5, 1, 4, 1, 3];
    private static readonly int[] SecondSmallest = [5, 4, 4, 3];
    private static readonly int[] Ranks = [0, 0, 1, 0, 1];

    [Fact]
    public void RunningKthSmallest_EveryImplementation_ReadsTheSecondSmallest() =>
        Assert.All(
            [
                OrderStatisticReadings.RunningKthSmallest(new OrderStatisticTreap<int>(new Random(1)), Values, 2),
                OrderStatisticReadings.RunningKthSmallest(new SortedArraySet<int>(), Values, 2),
                OrderStatisticReadings.RunningKthSmallest(new FenwickOrderStatisticSet(8), Values, 2),
            ],
            answers => Assert.Equal(SecondSmallest, answers));

    [Fact]
    public void RanksOnArrival_EveryImplementation_CountsTheSmallerValuesBefore() =>
        Assert.All(
            [
                OrderStatisticReadings.RanksOnArrival(new OrderStatisticTreap<int>(new Random(1)), Values),
                OrderStatisticReadings.RanksOnArrival(new SortedArraySet<int>(), Values),
                OrderStatisticReadings.RanksOnArrival(new FenwickOrderStatisticSet(8), Values),
            ],
            ranks => Assert.Equal(Ranks, ranks));
}
