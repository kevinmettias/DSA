using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountWaysToBuildRoomsInAnAntColony;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class CountWaysToBuildRoomsInAnAntColonyPromiseTests
{
    // Dataset case 55 (catalog index 57, after the two examples) has self-parent entries from 11
    // onward, so rooms 11-19 are unreachable from room 0 - past "0 <= prevRoom[i] < i".
    private static readonly int[] DroppedCaseIndexes = [57];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheSelfParentCase()
    {
        var cases = LeetCodeCatalog.Cases("count-ways-to-build-rooms-in-an-ant-colony");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: CountWaysToBuildRoomsInAnAntColonyPromise.IsKeptBy(
                testCase.Input<int[]>(0))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
