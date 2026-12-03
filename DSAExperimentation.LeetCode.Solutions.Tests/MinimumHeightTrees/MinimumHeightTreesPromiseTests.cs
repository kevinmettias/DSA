using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.MinimumHeightTrees;

namespace DSAExperimentation.LeetCode.Solutions.Tests.MinimumHeightTrees;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class MinimumHeightTreesPromiseTests
{
    // Case 18 has 18 edges for 18 nodes, case 24 14 for 14, case 47 14 for 13 and case 63 12 for 12. In
    // each, edges.length is not "n - 1", so the input is not the tree the statement guarantees.
    private static readonly int[] DroppedCaseIndexes = [18, 24, 47, 63];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheEdgeListsThatAreNoTreeOfNNodes()
    {
        var cases = LeetCodeCatalog.Cases("minimum-height-trees");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: MinimumHeightTreesPromise.IsKeptBy(
                testCase.Input<int>(0), testCase.Input<int[][]>(1))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
