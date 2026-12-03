using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.MaximumGeneticDifferenceQuery;

namespace DSAExperimentation.LeetCode.Solutions.Tests.MaximumGeneticDifferenceQuery;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class MaximumGeneticDifferenceQueryPromiseTests
{
    // Case 28 asks about node 49 of a 49-node tree (nodes 0 to 48); cases 18 and 54 ask about value
    // 210000, case 31 300000, case 42 262144 and case 51 327680. Each is past "0 <= vali <= 2 * 10^5" or
    // "0 <= nodei <= parents.length - 1".
    private static readonly int[] DroppedCaseIndexes = [18, 28, 31, 42, 51, 54];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheQueriesOutsideTheNodesAndValues()
    {
        var cases = LeetCodeCatalog.Cases("maximum-genetic-difference-query");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: MaximumGeneticDifferenceQueryPromise.IsKeptBy(
                testCase.Input<int[]>(0), testCase.Input<int[][]>(1))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
