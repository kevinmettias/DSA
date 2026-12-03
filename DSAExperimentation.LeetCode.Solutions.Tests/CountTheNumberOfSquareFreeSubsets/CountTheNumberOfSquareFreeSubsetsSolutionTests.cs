using DSAExperimentation.LeetCode.Solutions.CountTheNumberOfSquareFreeSubsets;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountTheNumberOfSquareFreeSubsets;

// Harness only: the algorithms live in CountTheNumberOfSquareFreeSubsetsSolution. One
// test method per strategy over one shared set of cases, so a failure names the
// strategy that broke (TwoSumTests precedent). The cases cover repeated 1s and
// values that each carry a squared factor on their own. LeetCode's published
// examples run in CatalogCaseTests.
public sealed partial class CountTheNumberOfSquareFreeSubsetsSolutionTests
{
    public static TheoryData<int[], long> Cases =>
        new()
        {
            { [1, 1], 3 }, // {1a}, {1b}, {1a,1b} - 1 never breaks square-freeness
            { [4, 8, 16], 0 }, // every value already has a squared factor of 2 on its own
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
    public void CountByBruteForce_Cases_ReturnsSquareFreeSubsetCount(int[] nums, long expected)
    {
        var actual = CountTheNumberOfSquareFreeSubsetsSolution.CountByBruteForce(nums);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void CountByBitmaskMemo_Cases_ReturnsSquareFreeSubsetCount(int[] nums, long expected)
    {
        var actual = CountTheNumberOfSquareFreeSubsetsSolution.CountByBitmaskMemo(nums);
        Assert.Equal(expected, actual);
    }

    // Regression for the int mask's wrap at 31 and 32 elements: the unsigned 64-bit
    // bound is a real subset count through 63 elements.
    [Theory]
    [MemberData(nameof(BoundCases))]
    public void SubsetMaskBound_WidthsAtAndPastAnIntMask_CountsEverySubset(int elementCount, ulong expected) =>
        Assert.Equal(expected, CountTheNumberOfSquareFreeSubsetsSolution.SubsetMaskBound(elementCount));

    [Fact]
    public void CountByBruteForce_SixtyFourElements_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CountTheNumberOfSquareFreeSubsetsSolution.CountByBruteForce(new int[64]));
}
