using DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountWaysToBuildRoomsInAnAntColony;

// Harness only. Pinning every strategy to the same cases is
// what proves the precomputed-factorial table agrees with the straightforward per-node
// one, and the fold with the recursion it stands for - a check the benchmark alone could
// never make.
public sealed partial class CountWaysToBuildRoomsInAnAntColonySolutionTests
{
    public static TheoryData<int[], int> Cases =>
        new()
        {
            { [-1], 1 },

            // Rooms 1 and 2 beside each other with two rooms each behind them: 4!/(2! * 2!) = 6 is
            // LC 1916's second example, and one child fewer on one side leaves 4 orders of 3.
            { [-1, 0, 0, 1, 2], 6 },
            { [-1, 0, 0, 1], 3 },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void WaysToBuildOrderByPostOrderRecursion_Cases_ReturnsDistinctBuildOrderCount(
        int[] prevRoom, int expected) =>
        Assert.Equal(
            expected,
            CountWaysToBuildRoomsInAnAntColonySolution.WaysToBuildOrderByPostOrderRecursion(prevRoom));

    [Theory]
    [MemberData(nameof(Cases))]
    public void WaysToBuildOrderByPerNodeFactorial_Cases_ReturnsDistinctBuildOrderCount(
        int[] prevRoom, int expected) =>
        Assert.Equal(
            expected,
            CountWaysToBuildRoomsInAnAntColonySolution.WaysToBuildOrderByPerNodeFactorial(prevRoom));

    [Theory]
    [MemberData(nameof(Cases))]
    public void WaysToBuildOrderByPrecomputedFactorials_Cases_ReturnsDistinctBuildOrderCount(
        int[] prevRoom, int expected) =>
        Assert.Equal(
            expected,
            CountWaysToBuildRoomsInAnAntColonySolution.WaysToBuildOrderByPrecomputedFactorials(prevRoom));

    [Theory]
    [MemberData(nameof(Cases))]
    public void WaysToBuildOrderBySubtreeSizes_Cases_ReturnsDistinctBuildOrderCount(
        int[] prevRoom, int expected) =>
        Assert.Equal(expected, CountWaysToBuildRoomsInAnAntColonySolution.WaysToBuildOrderBySubtreeSizes(prevRoom));
}
