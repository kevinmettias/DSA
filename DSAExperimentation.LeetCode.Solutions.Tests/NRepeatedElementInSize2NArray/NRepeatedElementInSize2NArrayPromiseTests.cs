using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.NRepeatedElementInSize2NArray;

namespace DSAExperimentation.LeetCode.Solutions.Tests.NRepeatedElementInSize2NArray;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops lacks the statement's 2n shape with one value filling n slots, and every one it
// keeps has it.
public sealed partial class NRepeatedElementInSize2NArrayPromiseTests
{
    public static TheoryData<int[], bool> Inputs =>
        new()
        {
            { [1, 2, 3, 3], true },
            { [5, 1, 5, 2, 5, 3, 5, 4], true },
            { [9876, 5432, 1234, 8765, 4321, 1234, 9876, 5432, 8765, 4321, 9876, 1234], false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenOneElementFillsHalf(int[] nums, bool expected)
        => Assert.Equal(expected, NRepeatedElementInSize2NArrayPromise.IsKeptBy(nums));

    [Fact]
    public void IsKeptBy_CatalogCases_DropsEveryCaseWithoutTheStated2NShape()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("n-repeated-element-in-size-2n-array"),
            testCase => NRepeatedElementInSize2NArrayPromise.IsKeptBy(testCase.Input<int[]>(0)),
            88,
            testCase => HasStatedShape(testCase.Input<int[]>(0)));

    // The statement's "2n numbers, n + 1 of them unique, one of those repeated n times".
    private static bool HasStatedShape(int[] nums)
    {
        var half = nums.Length / 2;
        var counts = nums.GroupBy(value => value).Select(group => group.Count()).ToArray();

        return nums.Length % 2 == 0 && counts.Length == half + 1 && counts.Contains(half);
    }
}
