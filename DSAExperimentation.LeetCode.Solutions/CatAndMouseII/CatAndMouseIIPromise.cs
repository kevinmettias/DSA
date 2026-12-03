namespace DSAExperimentation.LeetCode.Solutions.CatAndMouseII;

// LC 1728's promise about its input: the grid is a rectangle. The statement gives the environment as a
// "grid" "of size rows x cols", and states "rows == grid.length" and "cols = grid[i].length", so every
// row is the same width. LeetCode's judge never poses another shape. Two of the dataset's cases are
// ragged - case 12 has rows of 5, 5 and 6 cells, and case 46 rows of 7, 7, 7, 8 and 8 - and every
// strategy reads the grid as a rectangular board, so a short row runs off the end. A harness that runs
// them asks this first.
internal static class CatAndMouseIIPromise
{
    public static bool IsKeptBy(string[] grid, int catJump, int mouseJump) =>
        grid.Length > 0 && grid.All(row => row.Length == grid[0].Length);
}
