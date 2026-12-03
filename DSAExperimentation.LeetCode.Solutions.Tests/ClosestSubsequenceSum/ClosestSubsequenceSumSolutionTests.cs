using DSAExperimentation.LeetCode.Solutions.ClosestSubsequenceSum;

namespace DSAExperimentation.LeetCode.Solutions.Tests.ClosestSubsequenceSum;

// Harness only: both strategies live in ClosestSubsequenceSumSolution and are
// asserted against the same cases, so a failure names the strategy that broke.
// The full 2^n subset scan was previously only a benchmark's baseline arm and went
// unasserted; it is under test here for the first time, against the same meet-in-
// the-middle answers.
public sealed partial class ClosestSubsequenceSumSolutionTests
{
    public static TheoryData<int[], int, int> Cases =>
        new()
        {
            { [-1, -2, -3], -4, 0 },
            { [5], 3, 2 },
            { [1], 0, 0 },
        };

    // The widths at and past an int mask's wrap, and the last width an unsigned 64-bit
    // mask counts, each with the subset count it must give (P0.1-W2's regression).
    public static TheoryData<int, ulong> BoundCases =>
        new()
        {
            { 31, 2_147_483_648UL },
            { 32, 4_294_967_296UL },
            { 33, 8_589_934_592UL },
            { 63, 9_223_372_036_854_775_808UL },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void MinAbsoluteDifferenceByBruteForceSubsets_Cases_ReturnsClosestAchievableSum(
        int[] nums, int goal, int expected)
    {
        var actual = ClosestSubsequenceSumSolution.MinAbsoluteDifferenceByBruteForceSubsets(nums, goal);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MinAbsoluteDifferenceByMeetInTheMiddle_Cases_ReturnsClosestAchievableSum(
        int[] nums, int goal, int expected)
    {
        var actual = ClosestSubsequenceSumSolution.MinAbsoluteDifferenceByMeetInTheMiddle(nums, goal);

        Assert.Equal(expected, actual);
    }

    // Regression for P0.1-F3: an int mask wraps its bound at 31 (1 << 31 is negative)
    // and at 32 (1 << 32 is 1), so an array of 31, 32 or 33 elements was not counted
    // fully. The unsigned 64-bit bound is a real count through 63 elements.
    [Theory]
    [MemberData(nameof(BoundCases))]
    public void SubsetMaskBound_WidthsAtAndPastAnIntMask_CountsEverySubset(int elementCount, ulong expected) =>
        Assert.Equal(expected, ClosestSubsequenceSumSolution.SubsetMaskBound(elementCount));

    [Fact]
    public void MinAbsoluteDifferenceByBruteForceSubsets_SixtyFourElements_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ClosestSubsequenceSumSolution.MinAbsoluteDifferenceByBruteForceSubsets(new int[64], goal: 0));
}
