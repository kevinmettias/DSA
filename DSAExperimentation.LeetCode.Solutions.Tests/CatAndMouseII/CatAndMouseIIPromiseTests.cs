using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.CatAndMouseII;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CatAndMouseII;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class CatAndMouseIIPromiseTests
{
    // Case 12 is rows of 5, 5 and 6 cells, and case 46 rows of 7, 7, 7, 8 and 8. In both, a row's length
    // is not "cols = grid[i].length", so the grid is no rows x cols rectangle.
    private static readonly int[] DroppedCaseIndexes = [12, 46];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheNonRectangularGrids()
    {
        var cases = LeetCodeCatalog.Cases("cat-and-mouse-ii");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: CatAndMouseIIPromise.IsKeptBy(
                testCase.Input<string[]>(0), testCase.Input<int>(1), testCase.Input<int>(2))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }
}
