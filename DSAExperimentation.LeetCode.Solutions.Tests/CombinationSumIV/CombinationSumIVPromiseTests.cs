using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.CombinationSumIV;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CombinationSumIV;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops records a count past a signed 32-bit int, and every one it keeps records one
// that fits.
public sealed partial class CombinationSumIVPromiseTests
{
    public static TheoryData<int[], int, bool> Inputs =>
        new()
        {
            { [1, 2, 3], 4, true },
            { [9], 3, true },
            { [1, 2, 3], 1001, false },
            { [1, 5, 10], 100, false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheCountIsASignedInt(int[] nums, int target, bool expected)
        => Assert.Equal(expected, CombinationSumIVPromise.IsKeptBy(nums, target));

    [Fact]
    public void IsKeptBy_CatalogCases_KeepsExactlyTheCasesInsideTheStatedGuarantee()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("combination-sum-iv"),
            testCase => CombinationSumIVPromise.IsKeptBy(testCase.Input<int[]>(0), testCase.Input<int>(1)),
            42,
            testCase => IsWithinStatedBounds(testCase.Input<int[]>(0), testCase.Input<int>(1))
                && CatalogPromiseAssertions.IsASignedInt(testCase.ExpectedOutput));

    // The statement's "1 <= nums.length <= 200", "1 <= nums[i] <= 1000" and "1 <= target <= 1000".
    private static bool IsWithinStatedBounds(int[] nums, int target) =>
        nums.Length is >= 1 and <= 200
            && target is >= 1 and <= 1000
            && nums.All(num => num is >= 1 and <= 1000);
}
