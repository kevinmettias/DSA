using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.MaximumAndSumOfArray;

namespace DSAExperimentation.LeetCode.Solutions.Tests.MaximumAndSumOfArray;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class MaximumAndSumOfArrayPromiseTests
{
    // Cases 20, 22, 30, 46 and 60 have 15 numbers in 7 slots, case 25 has 19 in 9, case 36 has 18 in 8 and
    // case 68 has 15 in 5. In each, n = nums.length is more than "2 * numSlots".
    // P2.8a's re-import kept the out-of-bounds dataset rows, so catalog positions shift.
    private static readonly int[] DroppedCaseIndexes = [21, 24, 27, 32, 39, 41, 50, 65, 80];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheInputsWithMoreNumbersThanTwoPerSlot()
    {
        var cases = LeetCodeCatalog.Cases("maximum-and-sum-of-array");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: MaximumAndSumOfArrayPromise.IsKeptBy(
                testCase.Input<int[]>(0), testCase.Input<int>(1))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
