using DSAExperimentation.Relations.Orders.Schedules;
using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Tests.Relations.Orders.Schedules;

public sealed class SchedulingAlgorithmsTests
{
    // [3, 5] and then [5, 5]: both end at 5, and the one that starts first has to be placed first.
    [Fact]
    public void WeightedIntervals_WithEqualEnds_AreTakenInOrderOfTheirStarts()
    {
        Assert.Equal(2, SchedulingAlgorithms.WeightedIntervalScheduling([(5, 5, 1), (3, 5, 1)]));
    }

    [Fact]
    public void WeightedIntervals_MatchTheBestOfAllSubsets()
    {
        var random = new Random(3);
        for (var trial = 0; trial < 200; trial++)
        {
            var intervals = Enumerable.Range(0, 7).Select(_ => random.Next(8)).Select(start =>
                (Start: start, End: start + random.Next(4), Weight: random.Next(1, 9))).ToArray();
            var best = Enumerable.Range(0, 1 << intervals.Length)
                .Select(subset => intervals.Where((_, index) => (subset & (1 << index)) != 0).ToArray())
                .Where(chosen => IsDisjoint(chosen))
                .Max(chosen => chosen.Sum(interval => interval.Weight));

            Assert.Equal(best, SchedulingAlgorithms.WeightedIntervalScheduling(intervals));
        }
    }

    // A is 2×3, B is 3×2, and their product is 2×2; the other way round it is 3×3.
    [Fact]
    public void Freivalds_ChecksMatricesOfAnyShape()
    {
        int[][] wide = [[1, 2, 3], [4, 5, 6]];
        int[][] tall = [[1, 0], [0, 1], [1, 1]];

        Assert.True(Freivalds.Verify(wide, tall, [[4, 5], [10, 11]], 5));
        Assert.False(Freivalds.Verify(wide, tall, [[4, 5], [10, 12]], 5));
        Assert.True(Freivalds.Verify(tall, wide, [[1, 2, 3], [4, 5, 6], [5, 7, 9]], 5));
        Assert.False(Freivalds.Verify(tall, wide, [[1, 2, 3], [4, 5, 6], [5, 7, 8]], 5));
        Assert.Throws<ArgumentException>(() => Freivalds.Verify(wide, wide, [[1, 2], [3, 4]], 5));
    }

    // On the left, a matrix with no rows has a product with no rows, whatever it multiplies, and the claim
    // that it has is right. A jagged array with no rows cannot say how wide it is, so the width comes from
    // the vector. On the right it is not a product at all: the left matrix's columns have no rows to meet.
    [Fact]
    public void AProductWithNoRows_IsVerified_AndAMatrixWithNoRowsOnTheRight_IsRefused()
    {
        int[][] tall = [[1, 2], [3, 4], [5, 6]];

        Assert.True(Freivalds.Verify([], tall, [], 1));
        Assert.Throws<ArgumentException>(() => Freivalds.Verify(tall, [], [[], [], []], 1));
    }

    // 2¹⁶ · 2¹⁶ is 0 to a 32-bit number, and so is the product claimed here.
    [Fact]
    public void Freivalds_DoesNotLoseHighBits()
    {
        Assert.False(Freivalds.Verify([[65_536]], [[65_536]], [[0]], 1));
    }

    private static bool IsDisjoint((int Start, int End, int Weight)[] chosen)
    {
        var ordered = chosen.OrderBy(interval => interval.Start).ThenBy(interval => interval.End).ToArray();
        return ordered.Zip(ordered.Skip(1)).All(pair => pair.First.End <= pair.Second.Start);
    }
}
