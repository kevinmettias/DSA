using DSAExperimentation.LeetCode.Solutions.FindPolygonWithTheLargestPerimeter;

namespace DSAExperimentation.LeetCode.Solutions.Tests.FindPolygonWithTheLargestPerimeter;

// The reach's boundary, and beside it the subset-mask domain P0.1-W2 fixed: both are the
// strategy's outer limits, so they are pinned together. LeetCode's published examples and
// the brute-force baseline's answers run in CatalogCaseTests.
public sealed partial class FindPolygonWithTheLargestPerimeterReachTests
{
    // The widths at and past an int mask's wrap, and the last width an unsigned 64-bit
    // mask counts, each with the subset count it must give.
    public static TheoryData<int, ulong> BoundCases =>
        new()
        {
            { 31, 2_147_483_648UL },
            { 32, 4_294_967_296UL },
            { 33, 8_589_934_592UL },
            { 63, 9_223_372_036_854_775_808UL },
        };

    public static TheoryData<int[], long> Cases =>
        new()
        {
            { [2, 1, 2], 5 },
            { [5, 5, 5], 15 },

            // The longest side equals the sum of the rest, so no polygon closes.
            { [1, 1, 2], -1 },
        };

    [Fact]
    public void IsWithin_InputsAtTheReach_IsTrue() => Assert.True(FindPolygonWithTheLargestPerimeterReach.IsWithin(new int[6]));

    [Fact]
    public void IsWithin_NumsLengthPastTheReach_IsFalse() => Assert.False(FindPolygonWithTheLargestPerimeterReach.IsWithin(new int[7]));

    [Theory]
    [MemberData(nameof(Cases))]
    public void LargestPerimeterByBruteForceSubsets_Cases_ReturnsLargestPerimeter(int[] nums, long expected) =>
        Assert.Equal(expected, FindPolygonWithTheLargestPerimeterSolution.LargestPerimeterByBruteForceSubsets(nums));

    [Theory]
    [MemberData(nameof(Cases))]
    public void LargestPerimeterBySortedRunningSum_Cases_ReturnsLargestPerimeter(int[] nums, long expected) =>
        Assert.Equal(expected, FindPolygonWithTheLargestPerimeterSolution.LargestPerimeterBySortedRunningSum(nums));

    [Theory]
    [MemberData(nameof(BoundCases))]
    public void SubsetMaskBound_WidthsAtAndPastAnIntMask_CountsEverySubset(int elementCount, ulong expected) =>
        Assert.Equal(expected, FindPolygonWithTheLargestPerimeterSolution.SubsetMaskBound(elementCount));

    [Fact]
    public void LargestPerimeterByBruteForceSubsets_SixtyFourSides_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => FindPolygonWithTheLargestPerimeterSolution.LargestPerimeterByBruteForceSubsets(new int[64]));
}
