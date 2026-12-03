using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.CatAndMouseII;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CatAndMouseII;

// The promise's catalog cases, pinned by index: LeetCodeCatalog.Cases is the examples, then the dataset.
public sealed partial class CatAndMouseIIPromiseTests
{
    // Case 12 has rows of 5, 5 and 6 cells, and case 46 rows of 7, 7, 7, 8 and 8. In both, a row's length
    // is not "cols = grid[i].length", so the grid is no rows x cols rectangle. Cases 5, 14, 29, 31, 45 and
    // 51 break the statement's "There is only one of each character 'C', 'M', and 'F' in grid": 5 and 29
    // have no food, 31 and 45 no cat, 14 only a cat, and 51 only the food (L12 P0.1-W3).
    private static readonly int[] DroppedCaseIndexes = [5, 12, 14, 29, 31, 45, 46, 51];

    [Fact]
    public void IsKeptBy_CatalogCases_DropsTheNonRectangularGridsAndTheGridsWithoutOneOfEachMark()
    {
        var cases = LeetCodeCatalog.Cases("cat-and-mouse-ii");
        var outcomes = cases
            .Select((testCase, index) => (Index: index, Kept: CatAndMouseIIPromise.IsKeptBy(
                testCase.Input<string[]>(0), testCase.Input<int>(1), testCase.Input<int>(2))))
            .ToList();

        Assert.Equal(DroppedCaseIndexes, outcomes.Where(outcome => !outcome.Kept).Select(outcome => outcome.Index));
        Assert.Contains(outcomes, outcome => outcome.Kept);
    }

    // The one-of-each rule on its own, each grid missing one mark: the first is case 31's own grid, the
    // regression test for the missing 'C' P0.1-W3 found.
    [Fact]
    public void IsKeptBy_AGridMissingAMark_IsFalse()
    {
        var missingCat = CatAndMouseIIPromise.IsKeptBy(
            ["######", "#M...#", "#.#F#.", "#.....", "######"], 2, 3);
        var missingMouse = CatAndMouseIIPromise.IsKeptBy(
            ["######", "#.C..#", "#.#F#.", "#.....", "######"], 2, 3);
        var missingFood = CatAndMouseIIPromise.IsKeptBy(
            ["######", "#MC..#", "#.#.#.", "#.....", "######"], 2, 3);

        Assert.False(missingCat);
        Assert.False(missingMouse);
        Assert.False(missingFood);
    }
}
