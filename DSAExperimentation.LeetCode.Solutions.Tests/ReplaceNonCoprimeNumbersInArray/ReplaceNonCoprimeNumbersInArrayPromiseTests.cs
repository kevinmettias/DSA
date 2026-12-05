using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.ReplaceNonCoprimeNumbersInArray;

namespace DSAExperimentation.LeetCode.Solutions.Tests.ReplaceNonCoprimeNumbersInArray;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops records a final array with a value past the statement's 10^8, and every one it
// keeps records one under it. Three of the dropped cases the catalog already held: their final
// values fit an int, so the importer kept them, but they are past the bound the statement
// guarantees.
public sealed partial class ReplaceNonCoprimeNumbersInArrayPromiseTests
{
    private const int LargestFinalValue = 100_000_000;

    // The cases P2.8c imported and the three the catalog already held.
    private const int DroppedCaseCount = 16;

    public static TheoryData<int[], bool> Inputs =>
        new()
        {
            { [2, 3, 6], true },
            { [6, 4, 3], true },
            { [31, 32, 34, 38, 44, 46, 52, 58, 62, 68], false },
            { new int[100_001], false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenEveryFinalValueFitsTheStatementBound(int[] nums, bool expected)
        => Assert.Equal(expected, ReplaceNonCoprimeNumbersInArrayPromise.IsKeptBy(nums));

    [Fact]
    public void IsKeptBy_CatalogCases_KeepsExactlyTheCasesInsideTheStatedGuarantee()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("replace-non-coprime-numbers-in-array"),
            testCase => ReplaceNonCoprimeNumbersInArrayPromise.IsKeptBy(testCase.Input<int[]>(0)),
            DroppedCaseCount,
            testCase => IsWithinStatedBounds(testCase.Input<int[]>(0))
                && CatalogPromiseAssertions.IsWithinBound(testCase.ExpectedOutput, LargestFinalValue));

    // The statement's "1 <= nums.length <= 10^5" and "1 <= nums[i] <= 10^5".
    private static bool IsWithinStatedBounds(int[] nums) =>
        nums.Length is >= 1 and <= 100_000 && nums.All(num => num is >= 1 and <= 100_000);
}
