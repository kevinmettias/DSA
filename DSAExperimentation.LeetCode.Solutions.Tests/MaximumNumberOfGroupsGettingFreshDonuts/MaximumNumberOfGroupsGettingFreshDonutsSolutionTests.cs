using DSAExperimentation.LeetCode.Solutions.MaximumNumberOfGroupsGettingFreshDonuts;

namespace DSAExperimentation.LeetCode.Solutions.Tests.MaximumNumberOfGroupsGettingFreshDonuts;

// Harness only. Both strategies are MaximumNumberOfGroupsGettingFreshDonutsSolution's
// - this file pins them to the hand-verified case the original coverage carried, two
// edges the original left untested (a batchSize of 1, and groups that are all whole
// batches), and catalog case 56, the accumulator-overflow regression P0.1-W4b fixed.
// LeetCode's published examples run in CatalogCaseTests.
public sealed partial class MaximumNumberOfGroupsGettingFreshDonutsSolutionTests
{
    public static TheoryData<int, int[], int> Cases =>
        new()
        {
            // Remainders are {1,3,0,2}: the whole-batch group is happy for free, and
            // no ordering of remainders 1, 2 and 3 makes more than two of them happy
            // (1,3,2 makes the first happy by starting fresh and the last happy
            // because 1+3 completes a batch) - 1+2=3.
            { 4, [1, 3, 4, 6], 3 },
            // Every running total is a multiple of 1, so every group is happy.
            { 1, [1, 2, 3, 4], 4 },
            // Every group is already a whole batch, so the running residue never
            // leaves zero.
            { 3, [3, 6, 9], 3 },
            // LC 1815's catalog case 56, at the statement's largest length and size:
            // ten groups of 10^9 with batchSize 5, so every running total (0, 10^9,
            // 2 * 10^9, ...) is a multiple of 5 and all ten groups are happy. The
            // total reaches 10^10, past int, which wrapped the old accumulator.
            { 5, [1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000], 10 },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void MaxHappyGroupsByAllPermutations_Cases_ReturnsHappyGroupCount(
        int batchSize, int[] groups, int expected)
    {
        var actual = MaximumNumberOfGroupsGettingFreshDonutsSolution.MaxHappyGroupsByAllPermutations(batchSize, groups);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MaxHappyGroupsByMemoizedRecurrence_Cases_ReturnsHappyGroupCount(
        int batchSize, int[] groups, int expected)
    {
        var actual = MaximumNumberOfGroupsGettingFreshDonutsSolution.MaxHappyGroupsByMemoizedRecurrence(
            batchSize, groups);

        Assert.Equal(expected, actual);
    }
}
