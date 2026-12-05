using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountWaysToBuildRoomsInAnAntColony;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class CountWaysToBuildRoomsInAnAntColonyPromiseTests
{
    // Dataset case 55 (catalog index 57, after the two examples) has self-parent entries for rooms
    // 11-14 and 16-19, so those 8 rooms are unreachable from room 0 - past "Every room is reachable
    // from room 0 once all the rooms are built".
    private static readonly int[] DroppedCaseIndexes = [57];

    // A valid tree need not list every room's previous room below its own id, so the second valid
    // fixture keeps an unordered tree the statement allows; the other three pin one tree rule each
    // (a cycle, a self-parent, and a previous room outside the array).
    public static TheoryData<int[], bool> Inputs =>
        new()
        {
            { [-1, 0, 0], true },
            { [-1, 2, 0], true },
            { [-1, 2, 1], false },
            { [-1, 0, 2], false },
            { [-1, 0, 3], false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_ParentArray_HoldsWhenTheRoomsFormATreeRootedAtZero(int[] prevRoom, bool expected)
        => Assert.Equal(expected, CountWaysToBuildRoomsInAnAntColonyPromise.IsKeptBy(prevRoom));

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
